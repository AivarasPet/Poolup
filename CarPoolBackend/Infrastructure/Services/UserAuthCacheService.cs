using Carpool.Application.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace Carpool.Infrastructure.Services
{
    public class UserAuthCacheService : IUserAuthCacheService
    {
        private readonly IMemoryCache _cache;

        public UserAuthCacheService(IMemoryCache memoryCache)
        {
            _cache = memoryCache;
        }

        // Add a string to the cache
        public void SetVerificationRequestId(string phoneNumber, string requestId, TimeSpan expiration)
        {
            _cache.Set(phoneNumber, requestId, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration
            });
        }

        // Retrieve a string from the cache
        public string? GetVerificationRequestId(string request)
        {
            return _cache.TryGetValue(request, out string? value) ? value : null;
        }

        public void TrackRequest(string phoneNumber)
        {
            var cacheKey = GetRequestTrackingCacheKey(phoneNumber);
            var requestTimestamps = _cache.GetOrCreate(cacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
                return new List<DateTime>();
            });

            requestTimestamps!.Add(DateTime.UtcNow);
            _cache.Set(cacheKey, requestTimestamps);
        }

        public bool HasExceededRequestLimit(string phoneNumber, int maxRequests, TimeSpan period)
        {
            var cacheKey = GetRequestTrackingCacheKey(phoneNumber);
            if (!_cache.TryGetValue(cacheKey, out List<DateTime>? requestTimestamps))
            {
                return false;
            }

            var now = DateTime.UtcNow;
            requestTimestamps!.RemoveAll(timestamp => (now - timestamp) > period);
            _cache.Set(cacheKey, requestTimestamps);

            return requestTimestamps.Count >= maxRequests;
        }

        private static string GetRequestTrackingCacheKey(string phoneNumber)
        {
            return $"auth_requests:{phoneNumber}";
        }
    }
}
