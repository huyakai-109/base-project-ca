import { getAccessToken, getRefreshToken, request, setTokens } from './client'
import { getDeviceUuid } from './device'
import { readPermissions } from './token'
import type { ExecutionRes, ResultRes } from './types'

/** `LoginRes` */
interface LoginResult {
  token: string | null
  refreshToken: string | null
  accessFailedCount: number
  lockoutEnd: string | null
}

export interface SignedIn {
  permissions: string[]
}

/** Error codes of AuthControllerMsg the UI branches on. */
export const AuthErrorCodes = {
  invalidCredential: 'Auth.Login.InvalidCredential',
  lockedOut: 'Auth.Login.LockedOut',
} as const

export async function login(username: string, password: string, rememberMe = false): Promise<SignedIn> {
  const response = await request<ResultRes<LoginResult>>('/auth/login', {
    method: 'POST',
    body: {
      username,
      password,
      rememberMe,
      deviceUuid: getDeviceUuid(),
      deviceInfo: navigator.userAgent.slice(0, 250),
      locationInfo: Intl.DateTimeFormat().resolvedOptions().timeZone.slice(0, 150),
    },
  })

  const token = response.result?.token ?? null
  setTokens(token, response.result?.refreshToken ?? null)
  return { permissions: token === null ? [] : readPermissions(token) }
}

export async function logout(): Promise<void> {
  try {
    await request<ExecutionRes>('/auth/logout', {
      method: 'PUT',
      body: { deviceUuid: getDeviceUuid(), token: getAccessToken(), refreshToken: getRefreshToken() },
    })
  } finally {
    setTokens(null, null)
  }
}
