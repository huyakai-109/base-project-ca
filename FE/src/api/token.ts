/**
 * Reads the permission claims out of an access token, for presentation only (which
 * menu or button to show). The server checks every permission again; never trust
 * this for anything else. The signature is not verified here.
 */

/** Claim type of a permission, matching RolePolicyConstants.ClaimType on the server. */
const PERMISSION_CLAIM = 'RolePolicy'

export function readPermissions(token: string): string[] {
  try {
    const payload = token.split('.')[1] ?? ''
    const json = atob(payload.replace(/-/g, '+').replace(/_/g, '/'))
    const claims = JSON.parse(json) as Record<string, unknown>
    const value = claims[PERMISSION_CLAIM]

    if (Array.isArray(value)) {
      return value.filter((item): item is string => typeof item === 'string')
    }

    return typeof value === 'string' ? [value] : []
  } catch {
    return []
  }
}
