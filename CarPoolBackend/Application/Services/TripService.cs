using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Interfaces.Services;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum;
using Carpool.Domain.Filters;

namespace Carpool.Application.Services
{
    public class TripService : ITripService
    {
        private readonly ITripRepository _tripRepository;
        private readonly IUserTokenService _userTokenService;
        private readonly IWebCache _webCache;

        public TripService(ITripRepository tripRepository, IUserTokenService userTokenService, IWebCache webCache)
        {
            _userTokenService = userTokenService;
            _tripRepository = tripRepository;
            _webCache = webCache;
        }

        public async Task<Trip> GetByIdAsync(int id) => await _tripRepository.GetByIdAsync(id);

        public async Task<ServiceResult<Trip>> SaveAsync(Trip domainObject)
        {
            if (domainObject.TripLocations.Count < 2 || domainObject.TripLocations.Count > 4 || domainObject.TripLocations.Select(tl => tl.Id).Distinct().Count() != domainObject.TripLocations.Count)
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

            // TODO: Add validation if car belongs to driver

            if (!domainObject.IsNew)
            {
                Trip current = await _tripRepository.GetByIdAsync(domainObject.Id);
                if (domainObject.DriverId != current.DriverId)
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

            Trip result = await _tripRepository.SaveAsync(domainObject);
            return new ServiceResult<Trip>()
            {
                Result = result
            };
        }

        public async Task<IEnumerable<Trip>> SearchAsync(TripFilter predicate)
        {
            var results = await _tripRepository.SearchAsync(predicate);
            return results;
        }
    }
}
