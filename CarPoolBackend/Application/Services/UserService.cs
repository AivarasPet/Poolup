using AutoMapper;
using Carpool.Application.DTOs;
using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Interfaces.Services;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Application.DTOs;
using Carpool.Domain.Enum;
using Carpool.Application.Queries;
using Microsoft.Extensions.Logging;

namespace Carpool.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPhotoStorageService _photoStorageService;
        private readonly ILogger<UserService> _logger;
        private readonly IMapper _mapper;

        public UserService(
            IUserRepository userRepository,
            IPhotoStorageService photoStorageService,
            ILogger<UserService> logger,
            IMapper mapper)
        {
            _userRepository = userRepository;
            _photoStorageService = photoStorageService;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<IEnumerable<User>> SearchAsync(GetUsersQuery predicate)
        {
            return await _userRepository.SearchAsync(predicate);
        }

        public async Task<User> SaveAsync(User domainObject)
        {
            return await _userRepository.SaveAsync(domainObject);
        }

        public async Task<User?> GetByIdAsync(int id) => await _userRepository.GetByIdAsync(id);

        public async Task<UserInfoServiceDto> SaveInfoAsync(SaveUserInfoCommand command)
        {
            var userInfo = _mapper.Map<UserInfo>(command);
            var savedUserInfo = await _userRepository.SaveInfoAsync(userInfo);
            return _mapper.Map<UserInfoServiceDto>(savedUserInfo);
        }

        public async Task<bool> UpdateDeviceTokenAsync(int userId, string deviceToken, DeviceType deviceType)
            => await _userRepository.UpdateDeviceTokenAsync(userId, deviceToken, deviceType);

        public async Task<UserPreviewServiceDto?> GetUserPreviewAsync(int userId)
            => await _userRepository.GetUserPreviewAsync(userId);

        public async Task<ServiceResult<bool>> SoftDeleteUserAsync(int userId)
        {
            try
            {
                _logger.LogInformation("Starting soft deletion for user {UserId}", userId);

                // Get user info before deletion to handle photo cleanup
                var user = await _userRepository.GetByIdAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning("User {UserId} not found for deletion", userId);
                    return ServiceResult<bool>.Error(SystemErrorCodes.UserNotFound);
                }

                // Delete user avatar photo if it exists
                if (user.Info?.PhotoUrl != null)
                {
                    try
                    {
                        await _photoStorageService.DeletePhotoAsync(userId);
                        _logger.LogInformation("Deleted avatar photo for user {UserId}", userId);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to delete avatar photo for user {UserId}", userId);
                        // Continue with user deletion even if photo deletion fails
                    }
                }

                // Perform soft deletion
                var deletionResult = await _userRepository.SoftDeleteAsync(userId);
                if (!deletionResult)
                {
                    _logger.LogError("Failed to soft delete user {UserId}", userId);
                    return ServiceResult<bool>.Error(SystemErrorCodes.UnexpectedError);
                }

                _logger.LogInformation("Successfully soft deleted user {UserId}", userId);
                return ServiceResult<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during soft deletion of user {UserId}", userId);
                return ServiceResult<bool>.Error(SystemErrorCodes.UnexpectedError);
            }
        }
    }
}
