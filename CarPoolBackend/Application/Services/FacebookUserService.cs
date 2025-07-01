using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Interfaces.Services;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum;
using Microsoft.Extensions.Logging;

namespace Carpool.Application.Services
{
    public class FacebookUserService : IFacebookUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserService _userService;
        private readonly ILogger<FacebookUserService> _logger;

        public FacebookUserService(
            IUserRepository userRepository,
            IUserService userService,
            ILogger<FacebookUserService> logger)
        {
            _userRepository = userRepository;
            _userService = userService;
            _logger = logger;
        }

        public async Task<ServiceResult<FacebookAuthResult>> GetOrCreateUserFromFacebookDataAsync(
            string facebookId, 
            string? email, 
            string? firstName, 
            string? lastName)
        {
            if (string.IsNullOrEmpty(facebookId))
            {
                return ServiceResult<FacebookAuthResult>.Error(SystemErrorCodes.FacebookTokenInvalid);
            }

            var userId = await _userRepository.GetByFacebookId(facebookId);
            bool isNewUser = !userId.HasValue || userId == 0;

            if (isNewUser)
            {
                var newUser = await CreateNewUserAsync(facebookId, email, firstName, lastName);
                if (newUser == null)
                {
                    return ServiceResult<FacebookAuthResult>.Error(SystemErrorCodes.UserCreationFailed);
                }

                var result = new FacebookAuthResult
                {
                    UserId = newUser.Id,
                    IsNewUser = true
                };

                _logger.LogInformation("Created new user from Facebook: {FacebookId}", facebookId);
                return ServiceResult<FacebookAuthResult>.Success(result);
            }
            else
            {
                var updated = await UpdateExistingUserAsync(userId!.Value, email, firstName, lastName);
                if (updated)
                {
                    _logger.LogInformation("Updated user data from Facebook: {FacebookId}", facebookId);
                }
                else
                {
                    _logger.LogInformation("Existing user authenticated via Facebook: {FacebookId}", facebookId);
                }

                var result = new FacebookAuthResult
                {
                    UserId = userId!.Value,
                    IsNewUser = false
                };

                return ServiceResult<FacebookAuthResult>.Success(result);
            }
        }

        private async Task<User?> CreateNewUserAsync(string facebookId, string? email, string? firstName, string? lastName)
        {
            try
            {
                var newUser = new User 
                { 
                    FacebookId = facebookId,
                    Email = email
                };
                
                if (!string.IsNullOrEmpty(firstName) || !string.IsNullOrEmpty(lastName))
                {
                    newUser.Info = new UserInfo
                    {
                        FirstName = firstName ?? "Facebook",
                        LastName = lastName ?? "User",
                        BirthDate = DateTime.UtcNow.AddYears(-18)
                    };
                }
                
                var savedUser = await _userService.SaveAsync(newUser);
                
                // Save UserInfo if it exists
                if (savedUser?.Info != null)
                {
                    savedUser.Info.UserId = savedUser.Id;
                    await _userRepository.SaveInfoAsync(savedUser.Info);
                }
                
                return savedUser;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create new user for Facebook ID: {FacebookId}", facebookId);
                return null;
            }
        }

        private async Task<bool> UpdateExistingUserAsync(int userId, string? email, string? firstName, string? lastName)
        {
            try
            {
                var existingUser = await _userRepository.GetByIdAsync(userId);
                if (existingUser == null)
                {
                    return false;
                }

                bool needsUpdate = false;
                
                if (string.IsNullOrEmpty(existingUser.Email) && !string.IsNullOrEmpty(email))
                {
                    existingUser.Email = email;
                    needsUpdate = true;
                }
                
                if (existingUser.Info == null && (!string.IsNullOrEmpty(firstName) || !string.IsNullOrEmpty(lastName)))
                {
                    existingUser.Info = new UserInfo
                    {
                        FirstName = firstName ?? "Facebook",
                        LastName = lastName ?? "User",
                        BirthDate = DateTime.UtcNow.AddYears(-18)
                    };
                    needsUpdate = true;
                }
                
                if (needsUpdate)
                {
                    await _userService.SaveAsync(existingUser);
                    
                    // Save UserInfo if it was created/updated
                    if (existingUser.Info != null)
                    {
                        existingUser.Info.UserId = existingUser.Id;
                        await _userRepository.SaveInfoAsync(existingUser.Info);
                    }
                    
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update existing user: {UserId}", userId);
                return false;
            }
        }
    }
}