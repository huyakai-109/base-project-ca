import { setPermissionsListener, setSessionExpiredListener } from '@/api/client'

/**
 * The signed-in state the UI renders from: whether there is a session and which
 * permissions it carries. A tiny external store (useSyncExternalStore), no library.
 */

export interface AuthSessionState {
  isAuthenticated: boolean
  permissions: readonly string[]
}

let state: AuthSessionState = { isAuthenticated: false, permissions: [] }
const listeners = new Set<() => void>()

function emit(next: AuthSessionState): void {
  state = next
  listeners.forEach((listener) => listener())
}

export const authSession = {
  getSnapshot: (): AuthSessionState => state,

  subscribe(listener: () => void): () => void {
    listeners.add(listener)
    return () => listeners.delete(listener)
  },

  signIn(permissions: readonly string[]): void {
    emit({ isAuthenticated: true, permissions })
  },

  signOut(): void {
    emit({ isAuthenticated: false, permissions: [] })
  },
}

setPermissionsListener((permissions) => emit({ isAuthenticated: true, permissions }))
setSessionExpiredListener(() => authSession.signOut())
