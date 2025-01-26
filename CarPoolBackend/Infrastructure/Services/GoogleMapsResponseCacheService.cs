using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Carpool.Infrastructure.Services
{
    public class GoogleMapsResponseCacheService : IMapsApiResponseCacheService
    {
        private readonly IMemoryCache _cache;
        private readonly ILogger<GoogleMapsResponseCacheService> _logger;
        private const string _cacheKeyPrefix = "google_maps:";

        public GoogleMapsResponseCacheService(IMemoryCache memoryCache, ILogger<GoogleMapsResponseCacheService> logger)
        {
            _cache = memoryCache;
            _logger = logger;
        }

        public T? GetResponse<T>(string key)
        {
            var cacheKey = GetCacheKey(key);
            if (_cache.TryGetValue(cacheKey, out T? cachedResponse))
            {
                return cachedResponse;
            }

            return default;
        }

        public void SetResponse<T>(string key, T response, TimeSpan expiration)
        {
            var cacheKey = GetCacheKey(key);
            _cache.Set(cacheKey, response, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration
            });
        }

        private static string GetCacheKey(string key)
        {
            return $"{_cacheKeyPrefix}{key}";
        }
    }
}
