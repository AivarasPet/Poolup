namespace Carpool.Application.Interfaces
{
    public interface IUserAuthCacheService
    {
        void SetVerificationRequestId(string phoneNumber, string request, TimeSpan expiration);
        string? GetVerificationRequestId(string phoneNumber);
        bool HasExceededRequestLimit(string phoneNumber, int maxRequests, TimeSpan period);
        bool HasExceededRequestLimit(int maxRequests, TimeSpan period);
        void TrackRequest(string phoneNumber);
    }
}
