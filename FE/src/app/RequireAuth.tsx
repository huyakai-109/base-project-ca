import type { ReactNode } from 'react'
import { Navigate, useLocation } from 'react-router'

import { useAuthSession } from '@/shared/hooks/useAuthSession'

interface RequireAuthProps {
  children: ReactNode
  /** Where to send a signed-out user; the current location is kept in `state.from`. */
  redirectTo?: string
}

/** Renders its children only for a signed-in user. Presentation only: the API enforces access. */
export function RequireAuth({ children, redirectTo = '/login' }: RequireAuthProps) {
  const { isAuthenticated } = useAuthSession()
  const location = useLocation()

  if (!isAuthenticated) {
    return <Navigate to={redirectTo} replace state={{ from: location }} />
  }

  return children
}
