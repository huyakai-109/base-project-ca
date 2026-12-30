import { HubConnectionBuilder, LogLevel, type HubConnection } from '@microsoft/signalr'

import { getAccessToken, getApiOrigin } from './client'

/** Client method names, matching BroadcastMethods on the server (Application/Dtos/Hub). */
export const RealtimeMethods = {
  notification: 'notification',
  forceLogout: 'forceLogout',
} as const

/**
 * The notifications hub. The token travels as ?access_token= (browsers cannot set
 * headers on a WebSocket upgrade); the server accepts it on /hubs only and closes
 * the connection when the token expires, and the reconnect asks for a fresh one.
 */
export function createNotificationConnection(): HubConnection {
  return new HubConnectionBuilder()
    .withUrl(`${getApiOrigin()}/hubs/notifications`, {
      accessTokenFactory: () => getAccessToken() ?? '',
    })
    .withAutomaticReconnect()
    .configureLogging(import.meta.env.DEV ? LogLevel.Information : LogLevel.Warning)
    .build()
}
