using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum;
using Carpool.Domain.SearchPredicates;

namespace Carpool.Application.Services
{
    public class TripService : ITripService
    {
        private readonly ITripRepository _tripRepository;
        private readonly IUserTokenService _userTokenService;

        public TripService(ITripRepository tripRepository, IUserTokenService userTokenService)
        {
            _userTokenService = userTokenService;
            _tripRepository = tripRepository;
        }

        public async Task<Trip> GetByIdAsync(int id) => await _tripRepository.GetByIdAsync(id);

        public async Task<ServiceResult<Trip>> SaveAsync(Trip domainObject)
        {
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
