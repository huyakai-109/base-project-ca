using Domain.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Realtime;

// Server-to-client only: each connection joins its user's group, so a message
// reaches that user on every tab and device.
[Authorize]
public class NotificationHub(ILogger<NotificationHub> logger) : Hub
{
    public static string UserGroup(Guid userId) => $"user:{userId}";

    public override async Task OnConnectedAsync()
    {
        var userId = Context.User?.Claims.GetUserIdNullable() ?? Guid.Empty;
        if (userId == Guid.Empty)
        {
            Context.Abort();
            return;
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, UserGroup(userId));
        logger.LogDebug("User {UserId} connected to notifications", userId);
        await base.OnConnectedAsync();
    }
}
