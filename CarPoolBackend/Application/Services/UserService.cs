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
        private readonly ITripReservationService _tripReservationService;
        private readonly IActiveTripRepository _activeTripRepository;
        private readonly ITripService _tripService;

        public UserService(
            IUserRepository userRepository,
            IPhotoStorageService photoStorageService,
            ILogger<UserService> logger,
            IMapper mapper,
            ITripReservationService tripReservationService,
            IActiveTripRepository activeTripRepository,
            ITripService tripService)
        {
            _userRepository = userRepository;
            _photoStorageService = photoStorageService;
            _logger = logger;
            _mapper = mapper;
            _tripReservationService = tripReservationService;
            _activeTripRepository = activeTripRepository;
            _tripService = tripService;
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

        public async Task<bool> UpdateDeviceTokenAsync(int userId, string deviceToken)
            => await _userRepository.UpdateDeviceTokenAsync(userId, deviceToken);

        public async Task<UserPreviewServiceDto?> GetUserPreviewAsync(int userId)
            => await _userRepository.GetUserPreviewAsync(userId);

        public async Task<ServiceResult<bool>> SoftDeleteUserAsync(int userId)
        {
            // TODO: consider doing a transaction here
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
                if (user.Info?.ProfileUrl != null)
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

                // Delete all trips owned by the user (which will expire reservations for those trips)
                var userTrips = await _activeTripRepository.GetUserUpcomingTripsAsync(userId);
                _logger.LogInformation("Found {Count} trips to delete for user {UserId}", userTrips.Count, userId);

                foreach (var trip in userTrips)
                {
                    try
                    {
                        await _tripService.DeleteAsync(trip.TripId, userId);
                        _logger.LogInformation("Deleted trip {TripId} for user {UserId}", trip.TripId, userId);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to delete trip {TripId} for user {UserId}", trip.TripId, userId);
                        // Continue deleting other trips even if one fails
                    }
                }

                // Expire user's reservations
                await _tripReservationService.ExpireReservationsForUserAsync(userId);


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
