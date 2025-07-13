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
                if (string.IsNullOrEmpty(deviceToken))
                {
                    _logger.LogWarning("Device token is null or empty");
                    return false;
                }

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
                _logger.LogInformation($"Successfully sent message: {response}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error sending Firebase notification to token {deviceToken}");
                return false;
            }
        }

        public async Task<bool> SendNotificationToUserAsync(int userId, string title, string body, Dictionary<string, string>? data = null)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(userId);
                
                if (user == null)
                {
                    _logger.LogWarning($"User with ID {userId} not found");
                    return false;
                }

                if (string.IsNullOrEmpty(user.DeviceToken))
                {
                    _logger.LogWarning($"User {userId} has no device token registered");
                    return false;
                }

                return await SendNotificationAsync(user.DeviceToken, title, body, data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error sending Firebase notification to user {userId}");
                return false;
            }
        }
    }
}