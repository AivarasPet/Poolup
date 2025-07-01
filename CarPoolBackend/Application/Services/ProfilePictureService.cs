using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Services;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum;
using Microsoft.Extensions.Logging;

namespace Carpool.Application.Services
{
    public class ProfilePictureService : IProfilePictureService
    {
        private readonly IUserPhotoService _userPhotoService;
        private readonly HttpClient _httpClient;
        private readonly ILogger<ProfilePictureService> _logger;

        public ProfilePictureService(
            IUserPhotoService userPhotoService,
            HttpClient httpClient,
            ILogger<ProfilePictureService> logger)
        {
            _userPhotoService = userPhotoService;
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<ServiceResult<bool>> UpdateProfilePictureIfNeededAsync(int userId, string? pictureUrl)
        {
            if (string.IsNullOrEmpty(pictureUrl))
            {
                return ServiceResult<bool>.Success(false);
            }

            try
            {
                var existingPhotos = await _userPhotoService.GetUserPhotos(new List<int> { userId });
                
                if (!ShouldUpdateProfilePicture(existingPhotos))
                {
                    _logger.LogDebug("Skipping profile picture download for user {UserId} - recently updated", userId);
                    return ServiceResult<bool>.Success(false);
                }

                var downloadResult = await DownloadProfilePictureAsync(pictureUrl);
                if (!downloadResult.IsSuccess || downloadResult.Result == null)
                {
                    return ServiceResult<bool>.Error(SystemErrorCodes.ProfilePictureDownloadFailed);
                }

                var uploadResult = await UploadProfilePictureAsync(userId, downloadResult.Result);
                if (!uploadResult.IsSuccess)
                {
                    return ServiceResult<bool>.Error(SystemErrorCodes.ProfilePictureUploadFailed);
                }

                _logger.LogInformation("Downloaded and saved profile picture for user: {UserId}", userId);
                return ServiceResult<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile picture for user: {UserId}", userId);
                return ServiceResult<bool>.Error(SystemErrorCodes.ProfilePictureUpdateFailed);
            }
        }

        private bool ShouldUpdateProfilePicture(List<UserPhoto> existingPhotos)
        {
            if (!existingPhotos.Any())
                return true;

            var lastPhotoDate = existingPhotos.Max(p => p.UploadDate);
            return DateTime.UtcNow - lastPhotoDate > TimeSpan.FromDays(7);
        }

        private async Task<ServiceResult<byte[]>> DownloadProfilePictureAsync(string pictureUrl)
        {
            try
            {
                var response = await _httpClient.GetAsync(pictureUrl);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Failed to download profile picture. Status: {StatusCode}", response.StatusCode);
                    return ServiceResult<byte[]>.Error(SystemErrorCodes.ProfilePictureDownloadFailed);
                }

                var imageData = await response.Content.ReadAsByteArrayAsync();
                return ServiceResult<byte[]>.Success(imageData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading profile picture from {PictureUrl}", pictureUrl);
                return ServiceResult<byte[]>.Error(SystemErrorCodes.ProfilePictureDownloadFailed);
            }
        }

        private async Task<ServiceResult<bool>> UploadProfilePictureAsync(int userId, byte[] imageData)
        {
            try
            {
                var userPhoto = new UserPhoto
                {
                    UserId = userId,
                    Photo = imageData,
                    UploadDate = DateTime.UtcNow
                };
                
                var uploadResult = await _userPhotoService.UploadPhoto(userPhoto);
                if (uploadResult.IsSuccess)
                {
                    return ServiceResult<bool>.Success(true);
                }
                else
                {
                    _logger.LogWarning("Failed to save profile picture for user: {UserId}", userId);
                    return ServiceResult<bool>.Error(SystemErrorCodes.ProfilePictureUploadFailed);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading profile picture for user: {UserId}", userId);
                return ServiceResult<bool>.Error(SystemErrorCodes.ProfilePictureUploadFailed);
            }
        }
    }
}