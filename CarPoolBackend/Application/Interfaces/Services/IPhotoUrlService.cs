namespace Carpool.Application.Interfaces.Services
{
    public interface IPhotoUrlService
    {
        /// <summary>
        /// Transforms a photo URL based on user ID and current storage strategy
        /// </summary>
        /// <param name="profileUrl">The original profile URL (may be null)</param>
        /// <param name="userId">User ID for generating fallback URLs</param>
        /// <returns>Transformed photo URL or null if no photo available</returns>
        string? TransformPhotoUrl(string? profileUrl, int userId);
    }
}