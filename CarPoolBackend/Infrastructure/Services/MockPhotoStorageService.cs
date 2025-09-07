using Carpool.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace Carpool.Infrastructure.Services
{
    /// <summary>
    /// Mock photo storage service for testing environments
    /// </summary>
    public class MockPhotoStorageService : IPhotoStorageService
    {
        private readonly ILogger<MockPhotoStorageService> _logger;
        private readonly Dictionary<int, string> _userPhotos = new();

        public MockPhotoStorageService(ILogger<MockPhotoStorageService> logger)
        {
            _logger = logger;
        }

        public async Task<string> SavePhotoAsync(int userId, byte[] photoData, string contentType = "image/jpeg")
        {
            try
            {
                // Simulate photo upload with a mock URL
                var mockPhotoUrl = $"/photos/{userId}.png";
                _userPhotos[userId] = mockPhotoUrl;
                
                _logger.LogInformation("Mock photo saved for user {UserId}: {PhotoUrl}", userId, mockPhotoUrl);
                
                // Add small delay to simulate network operation
                await Task.Delay(100);
                
                return await Task.FromResult(mockPhotoUrl);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving mock photo for user {UserId}", userId);
                throw;
            }
        }

        public async Task<bool> DeletePhotoAsync(int userId)
        {
            try
            {
                var removed = _userPhotos.Remove(userId);
                _logger.LogInformation("Mock photo deleted for user {UserId}: {Success}", userId, removed);
                
                // Add small delay to simulate network operation  
                await Task.Delay(50);
                
                return await Task.FromResult(removed);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting mock photo for user {UserId}", userId);
                return await Task.FromResult(false);
            }
        }

        public async Task<bool> PhotoExistsAsync(int userId)
        {
            return await Task.FromResult(_userPhotos.ContainsKey(userId));
        }

        public async Task<byte[]?> GetPhotoDataAsync(int userId)
        {
            if (!_userPhotos.ContainsKey(userId))
            {
                return await Task.FromResult<byte[]?>(null);
            }

            try
            {
                // Return a minimal 1x1 PNG as mock photo data
                var mockPhotoData = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8/5+hHgAHggJ/PchI7wAAAABJRU5ErkJggg==");
                
                _logger.LogInformation("Mock photo data retrieved for user {UserId}", userId);
                
                // Add small delay to simulate network operation
                await Task.Delay(50);
                
                return await Task.FromResult(mockPhotoData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting mock photo data for user {UserId}", userId);
                return await Task.FromResult<byte[]?>(null);
            }
        }
    }
}