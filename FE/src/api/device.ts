/**
 * The device id is not a credential: it lets login, refresh and logout address the
 * same refresh-token row across reloads, so unlike the access token it may live in
 * localStorage. This is the only place that touches storage for it.
 */

const STORAGE_KEY = 'baseprojectca.deviceUuid'

export function getDeviceUuid(): string {
  const existing = localStorage.getItem(STORAGE_KEY)

  if (existing !== null) {
    return existing
  }

  const created = crypto.randomUUID()
  localStorage.setItem(STORAGE_KEY, created)
  return created
}
