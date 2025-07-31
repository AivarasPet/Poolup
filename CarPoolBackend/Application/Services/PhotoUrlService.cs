using System.Text.RegularExpressions;

namespace Carpool.Application.Services
{
    public interface IPhotoUrlService
    {
        string? TransformPhotoUrl(string? photoUrl, int userId);
    }

    public class PhotoUrlService : IPhotoUrlService
    {
        public string? TransformPhotoUrl(string? photoUrl, int userId)
        {
            if (string.IsNullOrEmpty(photoUrl))
            {
                return null;
            }

            // If it's already an external URL (starts with http:// or https://), keep it as is
            if (photoUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || 
                photoUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return photoUrl;
            }

            // If it's a local file path starting with /photos/, convert to API endpoint
            if (photoUrl.StartsWith("/photos/", StringComparison.OrdinalIgnoreCase))
            {
                return $"/api/user-photos/photo/{userId}";
            }

            // For any other format, return as is (fallback)
            return photoUrl;
        }
    }
}