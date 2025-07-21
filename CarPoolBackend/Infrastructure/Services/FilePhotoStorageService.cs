using Carpool.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;

namespace Carpool.Infrastructure.Services
{
    public class FilePhotoStorageService : IPhotoStorageService
    {
        private readonly string _photoStoragePath;
        private readonly string _baseUrl;
        private readonly ILogger<FilePhotoStorageService> _logger;

        public FilePhotoStorageService(IConfiguration configuration, ILogger<FilePhotoStorageService> logger)
        {
            _photoStoragePath = configuration.GetValue<string>("PhotoStorage:Path") ?? "wwwroot/photos";
            _baseUrl = configuration.GetValue<string>("PhotoStorage:BaseUrl") ?? "/photos";
            _logger = logger;

            // Ensure the directory exists
            Directory.CreateDirectory(_photoStoragePath);
        }

        public async Task<string> SavePhotoAsync(int userId, byte[] photoData, string contentType = "image/jpeg")
        {
            try
            {
                var extension = GetFileExtension(contentType);
                var fileName = $"{userId}{extension}";
                var filePath = Path.Combine(_photoStoragePath, fileName);

                // Delete existing photo if it exists
                await DeletePhotoAsync(userId);

                await File.WriteAllBytesAsync(filePath, photoData);
                
                var photoUrl = $"{_baseUrl}/{fileName}";
                _logger.LogInformation("Photo saved for user {UserId} at {PhotoUrl}", userId, photoUrl);
                
                return photoUrl;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving photo for user {UserId}", userId);
                throw;
            }
        }

        public async Task<bool> DeletePhotoAsync(int userId)
        {
            try
            {
                var extensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var deleted = false;

                foreach (var ext in extensions)
                {
                    var fileName = $"{userId}{ext}";
                    var filePath = Path.Combine(_photoStoragePath, fileName);
                    
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                        deleted = true;
                        _logger.LogDebug("Deleted photo {FilePath} for user {UserId}", filePath, userId);
                    }
                }

                return await Task.FromResult(deleted);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting photo for user {UserId}", userId);
                return false;
            }
        }

        public async Task<bool> PhotoExistsAsync(int userId)
        {
            try
            {
                var extensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                
                foreach (var ext in extensions)
                {
                    var fileName = $"{userId}{ext}";
                    var filePath = Path.Combine(_photoStoragePath, fileName);
                    
                    if (File.Exists(filePath))
                    {
                        return await Task.FromResult(true);
                    }
                }

                return await Task.FromResult(false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking photo existence for user {UserId}", userId);
                return false;
            }
        }

        public async Task<byte[]?> GetPhotoDataAsync(int userId)
        {
            try
            {
                var extensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                
                foreach (var ext in extensions)
                {
                    var fileName = $"{userId}{ext}";
                    var filePath = Path.Combine(_photoStoragePath, fileName);
                    
                    if (File.Exists(filePath))
                    {
                        return await File.ReadAllBytesAsync(filePath);
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading photo data for user {UserId}", userId);
                return null;
            }
        }

        private static string GetFileExtension(string contentType)
        {
            return contentType.ToLower() switch
            {
                "image/jpeg" or "image/jpg" => ".jpg",
                "image/png" => ".png",
                "image/webp" => ".webp",
                _ => ".jpg"
            };
        }
    }
}