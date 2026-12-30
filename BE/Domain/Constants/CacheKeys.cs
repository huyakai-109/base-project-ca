namespace Domain.Constants;

public class CacheKeys
{
    public struct ReadAfterWrite
    {
        public const string UserWrote = "User:{0}:Wrote";
    }

    public struct Example
    {
        public const string Detail = "Example:{0}";
        public static readonly TimeSpan Duration = TimeSpan.FromMinutes(10);
    }
}
