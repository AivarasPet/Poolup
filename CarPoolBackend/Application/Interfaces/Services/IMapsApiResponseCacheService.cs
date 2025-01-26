
namespace Carpool.Infrastructure.Services
{
    public interface IMapsApiResponseCacheService
    {
        T? GetResponse<T>(string key);
        void SetResponse<T>(string key, T response, TimeSpan expiration);
    }
}