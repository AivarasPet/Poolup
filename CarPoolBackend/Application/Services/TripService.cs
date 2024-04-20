using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;

namespace Carpool.Application.Services
{
    public class TripService : ITripService
    {
        private readonly ITripsRepository _tripsRepository;

        public TripService(ITripsRepository inquiriesRepository)
        {
            _tripsRepository = inquiriesRepository;
        }

        public Task<Trip> SaveAsync(Trip domainObject)
        {
            return _tripsRepository.SaveAsync(domainObject);
        }

        public Task<Trip> SaveAsync(Trip domainObject)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Trip>> SearchAsync(TripSearchPredicate predicate)
        {
            return _tripsRepository.SearchAsync(predicate);
        }

        Task<IEnumerable<Trip>> ITripService.SearchAsync(TripSearchPredicate predicate)
        {
            throw new NotImplementedException();
        }
    }
}
