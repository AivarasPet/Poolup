using Carpool.Application.Interfaces.Services;

namespace Carpool.Infrastructure.Services
{
    public class PhotoUrlService : IPhotoUrlService
    {
        public string? TransformPhotoUrl(string? profileUrl, int userId)
        {
            if (string.IsNullOrEmpty(profileUrl))
            {
                return null;
            }

            // For external URLs (like ImgBB), return as-is
            if (profileUrl.StartsWith("http://") || profileUrl.StartsWith("https://"))
            {
                return profileUrl;
            }

            // For local file references, transform to API endpoint
            return $"/api/user-photos/photo/{userId}";
        }
    }
}