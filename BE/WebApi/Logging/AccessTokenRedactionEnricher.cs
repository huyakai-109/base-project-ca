using System.Text.RegularExpressions;
using Serilog.Core;
using Serilog.Events;

namespace WebApi.Logging;

// SignalR sends the access token as ?access_token= on /hubs. This enricher
// redacts that value from every string property of every log event (path,
// request URI, exception message), whichever logger produced it.
public class AccessTokenRedactionEnricher : ILogEventEnricher
{
    private static readonly Regex AccessTokenPattern = new(
        "access_token=[^&\\s\"']+",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        foreach (var (key, value) in logEvent.Properties)
        {
            if (value is ScalarValue { Value: string text } && AccessTokenPattern.IsMatch(text))
            {
                var redacted = AccessTokenPattern.Replace(text, "access_token=REDACTED");
                logEvent.AddOrUpdateProperty(propertyFactory.CreateProperty(key, redacted));
            }
        }
    }
}
