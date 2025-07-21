namespace Carpool.Application.Interfaces.Services
{
    public interface IPhotoStorageService
    {
        /// <summary>
        /// Saves a photo and returns the URL to access it
        /// </summary>
        /// <param name="userId">User ID for the photo</param>
        /// <param name="photoData">Photo data as byte array</param>
        /// <param name="contentType">Content type (e.g., image/jpeg, image/png)</param>
        /// <returns>URL to access the saved photo</returns>
        Task<string> SavePhotoAsync(int userId, byte[] photoData, string contentType = "image/jpeg");

        /// <summary>
        /// Deletes a user's photo
        /// </summary>
        /// <param name="userId">User ID whose photo to delete</param>
        /// <returns>True if photo was deleted, false if it didn't exist</returns>
        Task<bool> DeletePhotoAsync(int userId);

        /// <summary>
        /// Checks if a user has a photo
        /// </summary>
        /// <param name="userId">User ID to check</param>
        /// <returns>True if user has a photo</returns>
        Task<bool> PhotoExistsAsync(int userId);

        /// <summary>
        /// Gets the photo data for a user (for direct access scenarios)
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <returns>Photo data if exists, null otherwise</returns>
        Task<byte[]?> GetPhotoDataAsync(int userId);
    }
}