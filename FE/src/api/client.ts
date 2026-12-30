import { getDeviceUuid } from './device'
import { readPermissions } from './token'
import type { ExecutionRes, ResultRes } from './types'

/**
 * The one place that talks to the API: base URL, auth header, envelope unwrapping,
 * one refresh-then-retry on 401. Nothing else in the app calls `fetch` directly.
 */

const baseUrl: string = import.meta.env.VITE_API_BASE_URL

/** The server origin without the `/api/v{n}` segment (SignalR hubs, absolute API paths). */
export function getApiOrigin(): string {
  return baseUrl.replace(/\/api\/v\d+\/?$/, '')
}

/**
 * The access token lives in memory only: never localStorage, never a URL. This API
 * returns the refresh token in the response body, so it is kept in sessionStorage
 * (one tab, cleared when the tab closes): a reload calls `refreshAccessToken` with it.
 */
let accessToken: string | null = null

const REFRESH_TOKEN_KEY = 'baseprojectca.refreshToken'

export function setTokens(token: string | null, refreshToken: string | null): void {
  accessToken = token

  if (refreshToken === null) {
    sessionStorage.removeItem(REFRESH_TOKEN_KEY)
  } else {
    sessionStorage.setItem(REFRESH_TOKEN_KEY, refreshToken)
  }
}

export function getRefreshToken(): string | null {
  return sessionStorage.getItem(REFRESH_TOKEN_KEY)
}

export function getAccessToken(): string | null {
  return accessToken
}

type PermissionsListener = (permissions: string[]) => void
type SessionExpiredListener = () => void

let permissionsListener: PermissionsListener | null = null
let sessionExpiredListener: SessionExpiredListener | null = null

/** shared/lib/authSession registers here, so api/ never imports React or shared/. */
export function setPermissionsListener(listener: PermissionsListener | null): void {
  permissionsListener = listener
}

export function setSessionExpiredListener(listener: SessionExpiredListener | null): void {
  sessionExpiredListener = listener
}

/** A failed call, carrying the server's error code so callers can branch on it. */
export class ApiError extends Error {
  readonly status: number
  readonly errorCode: string | null
  readonly validates: ExecutionRes['validates']

  constructor(status: number, body: ExecutionRes | null, fallback: string) {
    super(body?.error ?? fallback)
    this.name = 'ApiError'
    this.status = status
    this.errorCode = body?.errorCode ?? null
    this.validates = body?.validates ?? null
  }
}

type Method = 'GET' | 'POST' | 'PUT' | 'DELETE'

interface RequestOptions {
  method?: Method
  body?: unknown
  query?: Record<string, string | number | boolean | null | undefined>
  signal?: AbortSignal
}

function buildUrl(path: string, query?: RequestOptions['query']): string {
  const url = new URL(`${baseUrl}${path}`)

  for (const [key, value] of Object.entries(query ?? {})) {
    if (value !== undefined && value !== null && value !== '') {
      url.searchParams.set(key, String(value))
    }
  }

  return url.toString()
}

function authHeaders(): Record<string, string> {
  return accessToken === null ? {} : { Authorization: `Bearer ${accessToken}` }
}

/**
 * Sends the request once; on a 401 with a token in hand, refreshes (one shared
 * refresh for every concurrent caller) and retries exactly once.
 */
async function send(doFetch: () => Promise<Response>, isRetry = false): Promise<Response> {
  const response = await doFetch()

  if (response.status === 401 && !isRetry && accessToken !== null) {
    try {
      await sharedRefresh()
    } catch {
      endSession()
      return response
    }

    return send(doFetch, true)
  }

  if (response.status === 401) {
    endSession()
  }

  return response
}

function endSession(): void {
  setTokens(null, null)
  sessionExpiredListener?.()
}

async function unwrap<TResponse extends ExecutionRes>(response: Response, path: string): Promise<TResponse> {
  const payload = (await response.json().catch(() => null)) as TResponse | null

  if (!response.ok || payload === null || !payload.success) {
    throw new ApiError(response.status, payload, `Request to ${path} failed`)
  }

  return payload
}

/** JSON request; resolves with the whole envelope (`result`, `pagination`, `validates`). */
export async function request<TResponse extends ExecutionRes>(
  path: string,
  { method = 'GET', body, query, signal }: RequestOptions = {},
): Promise<TResponse> {
  const response = await send(() =>
    fetch(buildUrl(path, query), {
      method,
      headers: {
        Accept: 'application/json',
        ...(body === undefined ? {} : { 'Content-Type': 'application/json' }),
        ...authHeaders(),
      },
      body: body === undefined ? undefined : JSON.stringify(body),
      signal,
    }),
  )

  return unwrap<TResponse>(response, path)
}

/** Multipart upload: the browser sets the boundary header, so no Content-Type here. */
export async function requestMultipart<TResponse extends ExecutionRes>(
  path: string,
  method: 'POST' | 'PUT',
  formData: FormData,
  signal?: AbortSignal,
): Promise<TResponse> {
  const response = await send(() =>
    fetch(buildUrl(path), {
      method,
      headers: { Accept: 'application/json', ...authHeaders() },
      body: formData,
      signal,
    }),
  )

  return unwrap<TResponse>(response, path)
}

/**
 * A binary resource behind an authenticated GET (avatars, exports): an `<img src>`
 * cannot carry the bearer token. `path` may be relative to the API base or an
 * absolute `/api/v1/...` path. Never log the path or the token.
 */
export async function requestBlob(path: string, signal?: AbortSignal): Promise<Blob> {
  const url = path.startsWith('/api/') ? `${getApiOrigin()}${path}` : buildUrl(path)
  const response = await send(() => fetch(url, { headers: authHeaders(), signal }))

  if (!response.ok) {
    throw new ApiError(response.status, null, 'Request failed')
  }

  return response.blob()
}

interface AuthTokenResult {
  token: string | null
  refreshToken: string | null
}

/** PUT /auth/refresh: the expired access token and the refresh token, both in the body. */
export async function refreshAccessToken(): Promise<void> {
  const refreshToken = getRefreshToken()
  if (refreshToken === null || accessToken === null) {
    throw new ApiError(401, null, 'No session to refresh')
  }

  const response = await fetch(`${baseUrl}/auth/refresh`, {
    method: 'PUT',
    headers: { Accept: 'application/json', 'Content-Type': 'application/json' },
    body: JSON.stringify({ deviceUuid: getDeviceUuid(), token: accessToken, refreshToken }),
  })

  const payload = (await response.json().catch(() => null)) as ResultRes<AuthTokenResult> | null

  if (!response.ok || payload?.success !== true || payload.result?.token == null) {
    throw new ApiError(response.status, payload, 'Refresh failed')
  }

  setTokens(payload.result.token, payload.result.refreshToken)
  permissionsListener?.(readPermissions(payload.result.token))
}

/** One in-flight refresh shared by every concurrent 401 (and StrictMode's double effects). */
let inFlightRefresh: Promise<void> | null = null

function sharedRefresh(): Promise<void> {
  inFlightRefresh ??= refreshAccessToken().finally(() => {
    inFlightRefresh = null
  })

  return inFlightRefresh
}
