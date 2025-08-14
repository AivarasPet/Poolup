using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Interfaces.Services;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Application.DTOs;
using Carpool.Application.DTOs.Trips;
using Carpool.Domain.Enum;
using Carpool.Application.Queries;

namespace Carpool.Application.Services
{
    public class TripService : ITripService
    {
        private readonly IActiveTripRepository _activeTripRepository;
        private readonly IActiveTripReservationRepository _activeTripReservationRepository;
        private readonly ICarRepository _carRepository;
        private readonly IUserTokenService _userTokenService;
        private readonly IWebCache _webCache;

        public TripService(
            IActiveTripRepository activeTripRepository, 
            IActiveTripReservationRepository activeTripReservationRepository,
            IUserTokenService userTokenService, 
            IWebCache webCache, 
            ICarRepository carRepository)
        {
            _userTokenService = userTokenService;
            _activeTripRepository = activeTripRepository;
            _activeTripReservationRepository = activeTripReservationRepository;
            _webCache = webCache;
            _carRepository = carRepository;
        }

        public async Task DeleteAsync(int id, int userId)
            => await _activeTripRepository.DeleteAsync(id, userId); 

        public async Task<Trip?> GetByIdAsync(int id) => await _activeTripRepository.GetByIdAsync(id);
        public async Task<TripViewDto?> GetViewByIdAsync(int id) => await _activeTripRepository.GetViewByIdAsync(id);

        public async Task<ServiceResult<Trip>> SaveAsync(Trip domainObject)
        {
            if (domainObject.TripLocations.Count < 2 || domainObject.TripLocations.Count > 4 || domainObject.TripLocations.Where(tl => tl.Id != 0).Select(tl => tl.Id).Distinct().Count() != domainObject.TripLocations.Where(tl => tl.Id != 0).Count())
            {
                return ServiceResult<Trip>.Error(SystemErrorCodes.InvalidTripLocations);
            }

            if (domainObject.TripLocations.Select(tl => tl.Priority).Distinct().Count() != domainObject.TripLocations.Count)
            {
                return ServiceResult<Trip>.Error(SystemErrorCodes.TripLocationPrioritiesMustBeUnique);
            }

            // Validate amenity values exist and are distinct
            var amenityValidationResult = ValidateAmenities(domainObject.TripAmenities);
            if (amenityValidationResult != null)
            {
                return ServiceResult<Trip>.Error(amenityValidationResult.Value);
            }

            var car = await _carRepository.GetByIdAsync(domainObject.CarId, domainObject.DriverId);
            if(car == null)
            {
                return ServiceResult<Trip>.Error(SystemErrorCodes.UserHasNoAccessToThisCar);
            }

            if (!domainObject.IsNew)
            {
                // TODO: Move to repo
                Trip? current = await _activeTripRepository.GetByIdAsync(domainObject.Id);
                if (current == null || domainObject.DriverId != current.DriverId)
                {
                    return new ServiceResult<Trip>()
                    {   
                        ErrorCode = SystemErrorCodes.UserHasNoAccessToThisTrip
                    };
                }   
            }
            else
            {
                domainObject.DriverId = _userTokenService.UserId;
            }

            Trip result = await _activeTripRepository.SaveAsync(domainObject);
            return new ServiceResult<Trip>()
            {
                Result = result
            };
        }

        public async Task<PagedListDto<TripListItemDto>> SearchAsync(SearchTripsQuery predicate)
        {
            var results = await _activeTripRepository.SearchAsync(predicate);
            return results;
        }

        public async Task<List<UserTripDto>> GetUserUpcomingTripsAsync(int userId)
        {
            return await _activeTripRepository.GetUserUpcomingTripsAsync(userId);
        }

        public async Task<MyUpcomingTripsDto> GetMyUpcomingTripsAsync(int userId)
        {
            return await _activeTripRepository.GetMyUpcomingTripsAsync(userId);
        }

        private SystemErrorCodes? ValidateAmenities(List<TripAmenity> tripAmenities)
        {
            if (tripAmenities == null || !tripAmenities.Any())
                return SystemErrorCodes.InvalidModel;

            // Get all valid amenity value IDs from cache
            var allValidAmenityValueIds = _webCache.Amenities
                .SelectMany(a => a.Values)
                .Select(v => v.Id)
                .ToHashSet();

            // Check if all amenity value IDs exist
            foreach (var amenity in tripAmenities)
            {
                if (!allValidAmenityValueIds.Contains(amenity.AmenityValueId))
                {
                    return SystemErrorCodes.InvalidModel;
                }
            }

            // Check for duplicate amenities (user can't select multiple values for same amenity)
            var amenityValueDetails = tripAmenities
                .Select(ta => new
                {
                    AmenityValueId = ta.AmenityValueId,
                    AmenityId = _webCache.Amenities
                        .SelectMany(a => a.Values.Select(v => new { AmenityId = a.Id, ValueId = v.Id }))
                        .FirstOrDefault(av => av.ValueId == ta.AmenityValueId)?.AmenityId
                })
                .Where(x => x.AmenityId != null)
                .ToList();

            var duplicateAmenities = amenityValueDetails
                .GroupBy(x => x.AmenityId)
                .Where(g => g.Count() > 1)
                .ToList();

            if (duplicateAmenities.Any())
            {
                return SystemErrorCodes.AmenitiesMustBeDistinct;
            }

            return null; // No validation errors
        }
    }
}
