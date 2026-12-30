namespace Application.Dtos.Hub;

public class BroadcastMessage
{
    public string? Action { get; set; }
}

public class BroadcastMessage<T> : BroadcastMessage
{
    public T? Data { get; set; }
}

// Client method names: the frontend subscribes to these exact strings.
public static class BroadcastMethods
{
    public const string Notification = "notification";
    public const string ForceLogout = "forceLogout";
}
