using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Carpool.Application.Interfaces.Services;
using Carpool.Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Carpool.Infrastructure.Services
{
    public class ImgBBPhotoStorageService : IPhotoStorageService
    {
        private readonly ImgBBOptions _options;
        private readonly HttpClient _httpClient;
        private readonly ILogger<ImgBBPhotoStorageService> _logger;
        private readonly Dictionary<int, ImgBBPhotoInfo> _userPhotos = new();

        public ImgBBPhotoStorageService(
            IOptions<ImgBBOptions> options,
            HttpClient httpClient,
            ILogger<ImgBBPhotoStorageService> logger)
        {
            _options = options.Value;
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<string> SavePhotoAsync(int userId, byte[] photoData, string contentType = "image/jpeg")
        {
            try
            {
                // Delete existing photo first if it exists
                if (_userPhotos.ContainsKey(userId))
                {
                    await DeletePhotoAsync(userId);
                }

                var base64Image = Convert.ToBase64String(photoData);
                
                var formData = new MultipartFormDataContent();
                formData.Add(new StringContent(_options.ApiKey), "key");
                formData.Add(new StringContent(base64Image), "image");
                formData.Add(new StringContent($"user_{userId}"), "name");
                
                if (_options.ExpirationSeconds > 0)
                {
                    formData.Add(new StringContent(_options.ExpirationSeconds.ToString()), "expiration");
                }

                var response = await _httpClient.PostAsync(_options.BaseUrl, formData);
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("ImgBB upload failed with status {StatusCode}", response.StatusCode);
                    throw new HttpRequestException($"ImgBB upload failed: {response.StatusCode}");
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                var imgBBResponse = JsonSerializer.Deserialize<ImgBBResponse>(responseContent);

                if (imgBBResponse?.Success != true || string.IsNullOrEmpty(imgBBResponse.Data?.Url))
                {
                    _logger.LogError("ImgBB response invalid: {Response}", responseContent);
                    throw new InvalidOperationException("Invalid ImgBB response");
                }

                // Store both URL and delete URL for future management
                var photoInfo = new ImgBBPhotoInfo
                {
                    Url = imgBBResponse.Data.Url,
                    DeleteUrl = imgBBResponse.Data.DeleteUrl ?? string.Empty
                };
                
                _userPhotos[userId] = photoInfo;
                
                _logger.LogInformation("Photo uploaded to ImgBB for user {UserId}: {PhotoUrl}", userId, photoInfo.Url);
                return photoInfo.Url;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading photo to ImgBB for user {UserId}", userId);
                throw;
            }
        }

        public async Task<bool> DeletePhotoAsync(int userId)
        {
            if (!_userPhotos.TryGetValue(userId, out var photoInfo))
            {
                return false;
            }

            try
            {
                // Try to delete from ImgBB if delete URL is available
                if (!string.IsNullOrEmpty(photoInfo.DeleteUrl))
                {
                    var response = await _httpClient.GetAsync(photoInfo.DeleteUrl);
                    if (response.IsSuccessStatusCode)
                    {
                        _logger.LogInformation("Successfully deleted photo from ImgBB for user {UserId}", userId);
                    }
                    else
                    {
                        _logger.LogWarning("Failed to delete photo from ImgBB for user {UserId}, status: {StatusCode}", userId, response.StatusCode);
                    }
                }

                // Remove from local tracking regardless of ImgBB deletion result
                _userPhotos.Remove(userId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting photo from ImgBB for user {UserId}", userId);
                // Still remove from tracking even if deletion failed
                _userPhotos.Remove(userId);
                return false;
            }
        }

        public async Task<bool> PhotoExistsAsync(int userId)
        {
            return await Task.FromResult(_userPhotos.ContainsKey(userId));
        }

        public async Task<byte[]?> GetPhotoDataAsync(int userId)
        {
            if (!_userPhotos.TryGetValue(userId, out var photoInfo))
            {
                return null;
            }

            try
            {
                var response = await _httpClient.GetAsync(photoInfo.Url);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsByteArrayAsync();
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading photo data for user {UserId}", userId);
                return null;
            }
        }
    }

    internal class ImgBBPhotoInfo
    {
        public string Url { get; set; } = string.Empty;
        public string DeleteUrl { get; set; } = string.Empty;
    }

    internal class ImgBBResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }
        
        [JsonPropertyName("data")]
        public ImgBBData? Data { get; set; }
    }

    internal class ImgBBData
    {
        [JsonPropertyName("url")]
        public string? Url { get; set; }
        
        [JsonPropertyName("delete_url")]
        public string? DeleteUrl { get; set; }
    }
}