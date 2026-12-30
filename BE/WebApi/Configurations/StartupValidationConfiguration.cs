using Domain.Constants;

namespace WebApi.Configurations;

// Settings that services read once and rely on, checked together at startup so
// a missing value fails with a clear message instead of deep inside a request.
public static class StartupValidationConfiguration
{
    // HMAC-SHA512 (the token signature) needs a key of at least 64 bytes.
    private const int MinJwtSecretLength = 64;

    public static void ValidateStartupSettings(this IConfiguration configuration)
    {
        foreach (var key in new[] { ConfigKeys.Security.Jwt.Secret, ConfigKeys.Security.Jwt.RefreshSecret })
        {
            var secret = configuration[key];
            if (string.IsNullOrEmpty(secret) || secret.Length < MinJwtSecretLength)
            {
                throw new InvalidOperationException($"'{key}' must be configured with at least {MinJwtSecretLength} characters (user secrets or an environment variable).");
            }
        }

        if (configuration[ConfigKeys.Security.Jwt.Secret] == configuration[ConfigKeys.Security.Jwt.RefreshSecret])
        {
            throw new InvalidOperationException($"'{ConfigKeys.Security.Jwt.Secret}' and '{ConfigKeys.Security.Jwt.RefreshSecret}' must differ.");
        }

        foreach (var key in new[] { ConfigKeys.Databases.ReadDatabase, ConfigKeys.Databases.WriteDatabase, ConfigKeys.Databases.Quartz })
        {
            if (string.IsNullOrWhiteSpace(configuration[key]))
            {
                throw new InvalidOperationException($"'{key}' must be configured.");
            }
        }

        RequirePositive(configuration, ConfigKeys.Security.Jwt.ExpirationMinutes);
        RequirePositive(configuration, ConfigKeys.Security.Jwt.RefreshExpirationDays);
        RequirePositive(configuration, ConfigKeys.Security.Lockout.MaxFailedAccessAttempts);
        RequirePositive(configuration, ConfigKeys.Security.Lockout.DefaultLockoutMinutes);

        var timeZone = configuration[ConfigKeys.App.TimeZone];
        if (string.IsNullOrEmpty(timeZone))
        {
            throw new InvalidOperationException($"'{ConfigKeys.App.TimeZone}' must be configured.");
        }

        try
        {
            TimeZoneInfo.FindSystemTimeZoneById(timeZone);
        }
        catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException)
        {
            throw new InvalidOperationException($"'{ConfigKeys.App.TimeZone}' value '{timeZone}' is not a valid time zone.", ex);
        }
    }

    private static void RequirePositive(IConfiguration configuration, string key)
    {
        var value = configuration.GetSection(key).Get<int?>();
        if (value is null or < 1)
        {
            throw new InvalidOperationException($"'{key}' must be configured with a value of at least 1.");
        }
    }
}
