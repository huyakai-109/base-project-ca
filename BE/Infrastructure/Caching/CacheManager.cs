using Application.Interfaces.Caching;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using StackExchange.Redis;

namespace Infrastructure.Caching;

public class CacheManager(
    IConnectionMultiplexer? redis,
    ILogger<CacheManager> logger) : ICacheManager
{
    private readonly IDatabase? _redisDb = redis?.GetDatabase();

    public async Task<T?> GetData<T>(string key)
    {
        try
        {
            if (_redisDb == null) return default;

            var jsonData = await _redisDb.StringGetAsync(key);
            return !jsonData.IsNullOrEmpty
                ? JsonConvert.DeserializeObject<T>(jsonData!)
                : default;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[GetData] Redis connection error");
            return default;
        }
    }

    public async Task<bool> SetData<T>(string key, T data, TimeSpan duration)
    {
        try
        {
            if (_redisDb == null) return false;

            var jsonData = JsonConvert.SerializeObject(data);
            var res = await _redisDb.StringSetAsync(key, jsonData, duration);
            return res;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[SetData] Redis connection error");
            return false;
        }
    }

    public async Task<bool> RemoveCache(string key)
    {
        try
        {
            if (_redisDb == null) return false;

            var res = await _redisDb.KeyDeleteAsync(key);
            return res;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[RemoveCache] Redis connection error");
            return false;
        }
    }

    public async Task RemoveByPatternAsync(string pattern)
    {
        try
        {
            if (_redisDb == null || redis == null) return;

            var server = redis.GetServer(redis.GetEndPoints().First());
            var keys = server.Keys(pattern: pattern);
            var errorKey = new List<string>();
            foreach (var key in keys)
            {
                await _redisDb.KeyDeleteAsync(key);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[RemoveByPatternAsync] Redis connection error");
        }
    }
}
