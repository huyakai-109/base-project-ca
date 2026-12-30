using System.Text.Json.Serialization;
using System.Text.Json;
using Application.Interfaces.Hub;
using Domain.Constants;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Realtime;

public static class RealtimeInjection
{
    public const string HubPath = "/hubs/notifications";

    public static void AddRealtime(this IServiceCollection collection, IConfiguration configuration)
    {
        var signalR = collection.AddSignalR(options =>
        {
            options.KeepAliveInterval = TimeSpan.FromSeconds(15);
            options.ClientTimeoutInterval = TimeSpan.FromSeconds(30);
            options.MaximumReceiveMessageSize = 32 * 1024;
        }).AddJsonProtocol(options =>
        {
            options.PayloadSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            options.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });

        // Redis backplane: messages reach users connected to any API instance.
        var redis = configuration[ConfigKeys.Redis.Connection];
        if (!string.IsNullOrWhiteSpace(redis))
        {
            signalR.AddStackExchangeRedis(redis, options =>
                options.Configuration.ChannelPrefix = StackExchange.Redis.RedisChannel.Literal("signalr"));
        }

        collection.AddSingleton<IBroadcastMessageService, BroadcastMessageService>();
    }

    public static void UseRealtime(this WebApplication app)
    {
        // Closes the connection when the access token expires; the client
        // reconnects with a fresh token from its accessTokenFactory.
        app.MapHub<NotificationHub>(HubPath, options => options.CloseOnAuthenticationExpiration = true);
    }
}
