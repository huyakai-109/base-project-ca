import { useAuthSession } from './useAuthSession'

/** Presentation only: the API enforces the same permission on every endpoint. */
export function useHasPermission(permission: string): boolean {
  return useAuthSession().permissions.includes(permission)
}
