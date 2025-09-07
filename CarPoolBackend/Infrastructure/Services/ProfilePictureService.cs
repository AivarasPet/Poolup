using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;
using System.Net.Http;

namespace Carpool.Infrastructure.Services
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

        public async Task UpdateProfilePictureIfNeededAsync(int userId, string? pictureUrl)
        {
            if (string.IsNullOrEmpty(pictureUrl))
            {
                _logger.LogDebug("No picture URL provided for user {UserId}", userId);
                return;
            }

            try
            {
                // Check if user already has a photo
                var hasPhoto = await _photoStorageService.PhotoExistsAsync(userId);
                if (hasPhoto)
                {
                    _logger.LogDebug("User {UserId} already has a profile photo, skipping update", userId);
                    return;
                }

                // Download the image from the external URL
                var response = await _httpClient.GetAsync(pictureUrl);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Failed to download profile picture for user {UserId} from {PictureUrl}", userId, pictureUrl);
                    return;
                }

                var imageData = await response.Content.ReadAsByteArrayAsync();
                var contentType = response.Content.Headers.ContentType?.MediaType ?? "image/jpeg";

                // Save the image using the photo storage service
                var photoUrl = await _photoStorageService.SavePhotoAsync(userId, imageData, contentType);

                // Update user info with the new photo URL
                var user = await _userService.GetByIdAsync(userId);
                if (user?.Info != null)
                {
                    var command = new Carpool.Application.DTOs.SaveUserInfoCommand
                    {
                        UserId = userId,
                        FirstName = user.Info.FirstName,
                        LastName = user.Info.LastName,
                        ProfileUrl = photoUrl,
                        BirthDate = user.Info.BirthDate
                    };
                    await _userService.SaveInfoAsync(command);
                }

                _logger.LogInformation("Successfully updated profile picture for user {UserId}", userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile picture for user {UserId} from {PictureUrl}", userId, pictureUrl);
            }
        }
    }
}