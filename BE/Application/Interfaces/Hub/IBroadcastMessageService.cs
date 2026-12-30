using Application.Dtos.Hub;

namespace Application.Interfaces.Hub;

// Server-to-client messages over SignalR. Clients listen; they do not call the hub.
public interface IBroadcastMessageService
{
    Task SendMessageToAllAsync<T>(BroadcastMessage<T> message) where T : class;

    Task SendMessageToGroupAsync<T>(string groupName, BroadcastMessage<T> message) where T : class;

    // Every connection (tab, device) of one user.
    Task SendMessageToUserAsync<T>(Guid userId, BroadcastMessage<T> message) where T : class;
}
