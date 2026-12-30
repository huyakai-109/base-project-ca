import { useSyncExternalStore } from 'react'

import { authSession, type AuthSessionState } from '@/shared/lib/authSession'

export function useAuthSession(): AuthSessionState {
  return useSyncExternalStore(authSession.subscribe, authSession.getSnapshot)
}
