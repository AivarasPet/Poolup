using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Interfaces.Services;
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.Logging;

namespace Carpool.Infrastructure.Services
{
    public class FirebaseNotificationService : IFirebaseNotificationService
    {
        private readonly ILogger<FirebaseNotificationService> _logger;
        private readonly IUserRepository _userRepository;

        public FirebaseNotificationService(
            ILogger<FirebaseNotificationService> logger,
            IUserRepository userRepository)
        {
            _logger = logger;
            _userRepository = userRepository;
        }

        public async Task<bool> SendNotificationAsync(string deviceToken, string title, string body, Dictionary<string, string>? data = null)
        {
            try
            {
                _logger.LogInformation("Firebase SendNotificationAsync called with token: {tokenPrefix}***, title: {title}", 
                    deviceToken?.Substring(0, Math.Min(10, deviceToken?.Length ?? 0)), title);

                if (string.IsNullOrEmpty(deviceToken))
                {
                    _logger.LogWarning("Device token is null or empty");
                    return false;
                }

                // Check if Firebase is properly initialized
                if (FirebaseApp.DefaultInstance == null)
                {
                    _logger.LogWarning("Firebase app is not initialized. Skipping push notification.");
                    return false;
                }

                _logger.LogInformation("Firebase app is initialized, proceeding with notification send");

                var message = new Message()
                {
                    Token = deviceToken,
                    Notification = new Notification()
                    {
                        Title = title,
                        Body = body
                    },
                    Data = data
                };

                var response = await FirebaseMessaging.DefaultInstance.SendAsync(message);
                _logger.LogInformation("Successfully sent Firebase message: {response} to token: {tokenPrefix}***", response, deviceToken.Substring(0, Math.Min(10, deviceToken.Length)));
                return true;
            }
            catch (FirebaseMessagingException fmEx)
            {
                _logger.LogError(fmEx, "Firebase messaging error sending notification to token {tokenPrefix}***. Error code: {errorCode}", 
                    deviceToken.Substring(0, Math.Min(10, deviceToken.Length)), fmEx.MessagingErrorCode);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error sending Firebase notification to token {tokenPrefix}***", 
                    deviceToken.Substring(0, Math.Min(10, deviceToken.Length)));
                return false;
            }
        }

        public async Task<bool> SendNotificationToUserAsync(int userId, string title, string body, Dictionary<string, string>? data = null)
        {
            try
            {
                _logger.LogDebug("Attempting to send Firebase notification to user {userId}", userId);
                
                var user = await _userRepository.GetByIdAsync(userId);
                
                if (user == null)
                {
                    _logger.LogWarning("User with ID {userId} not found for Firebase notification", userId);
                    return false;
                }

                if (user.IsDeleted)
                {
                    _logger.LogDebug("Skipping Firebase notification for deleted user {userId}", userId);
                    return false;
                }

                if (string.IsNullOrEmpty(user.DeviceToken))
                {
                    _logger.LogDebug("User {userId} has no device token registered for Firebase notifications", userId);
                    return false;
                }

                return await SendNotificationAsync(user.DeviceToken, title, body, data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending Firebase notification to user {userId}", userId);
                return false;
            }
        }
    }
}