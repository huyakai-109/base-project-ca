import type { ReactNode } from 'react'

import { useHasPermission } from '@/shared/hooks/useHasPermission'

interface RequirePermissionProps {
  permission: string
  children: ReactNode
  fallback?: ReactNode
}

/** Hides what the user may not use. Presentation only: the API checks the same permission. */
export function RequirePermission({ permission, children, fallback = null }: RequirePermissionProps) {
  return useHasPermission(permission) ? children : fallback
}
