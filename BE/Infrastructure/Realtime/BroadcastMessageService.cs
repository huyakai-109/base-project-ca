using Application.Dtos.Hub;
using Application.Interfaces.Hub;
using Microsoft.AspNetCore.SignalR;

namespace Infrastructure.Realtime;

public class BroadcastMessageService(IHubContext<NotificationHub> hubContext) : IBroadcastMessageService
{
    public Task SendMessageToAllAsync<T>(BroadcastMessage<T> message) where T : class =>
        hubContext.Clients.All.SendAsync(message.Action ?? BroadcastMethods.Notification, message);

    public Task SendMessageToGroupAsync<T>(string groupName, BroadcastMessage<T> message) where T : class =>
        hubContext.Clients.Group(groupName).SendAsync(message.Action ?? BroadcastMethods.Notification, message);

    public Task SendMessageToUserAsync<T>(Guid userId, BroadcastMessage<T> message) where T : class =>
        hubContext.Clients.Group(NotificationHub.UserGroup(userId)).SendAsync(message.Action ?? BroadcastMethods.Notification, message);
}
