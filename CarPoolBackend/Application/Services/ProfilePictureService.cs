using Carpool.Application.DTOs;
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
        private readonly IPhotoStorageService _photoStorageService;
        private readonly IUserService _userService;
        private readonly HttpClient _httpClient;
        private readonly ILogger<ProfilePictureService> _logger;

        public ProfilePictureService(
            IPhotoStorageService photoStorageService,
            IUserService userService,
            HttpClient httpClient,
            ILogger<ProfilePictureService> logger)
        {
            _photoStorageService = photoStorageService;
            _userService = userService;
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
                var photoExists = await _photoStorageService.PhotoExistsAsync(userId);
                
                if (!ShouldUpdateProfilePicture(photoExists))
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

        private bool ShouldUpdateProfilePicture(bool photoExists)
        {
            // For now, always update if we don't have a photo
            // In the future, we could track last update time in UserInfo entity
            return !photoExists;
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
                var photoUrl = await _photoStorageService.SavePhotoAsync(userId, imageData);
                
                // Update user info with photo URL
                var user = await _userService.GetByIdAsync(userId);
                if (user?.Info != null)
                {
                    var updateCommand = new SaveUserInfoCommand
                    {
                        UserId = userId,
                        FirstName = user.Info.FirstName,
                        LastName = user.Info.LastName,
                        ProfileUrl = photoUrl,
                        BirthDate = user.Info.BirthDate
                    };
                    await _userService.SaveInfoAsync(updateCommand);
                    return ServiceResult<bool>.Success(true);
                }
                else
                {
                    _logger.LogWarning("Failed to get user info for user: {UserId}", userId);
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