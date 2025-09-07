namespace Carpool.Application.Interfaces.Services
{
    public interface IProfilePictureService
    {
        /// <summary>
        /// Updates a user's profile picture if needed based on external URL
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <param name="pictureUrl">External picture URL (e.g., from Facebook)</param>
        /// <returns>Task representing the async operation</returns>
        Task UpdateProfilePictureIfNeededAsync(int userId, string? pictureUrl);
    }
}