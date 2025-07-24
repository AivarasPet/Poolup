using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Interfaces.Services;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Dto.Trips;
using Carpool.Domain.Enum;
using Carpool.Domain.Filters;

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

            // Making sure only one amenity value is selected
            if (domainObject.TripAmenities
                    .Select(q => _webCache.Amenities
                        .SelectMany(z => z.Values)
                        .FirstOrDefault(av => av.Id == q.AmenityValueId))
                    .Where(av => av != null)
                    .GroupBy(av => av!.Id)
                    .Any(g => g.Count() > 1))
            {
                return ServiceResult<Trip>.Error(SystemErrorCodes.AmenitiesMustBeDistinct);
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

        public async Task<PagedListDto<TripListItemDto>> SearchAsync(TripFilter predicate)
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
    }
}
