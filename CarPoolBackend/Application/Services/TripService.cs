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

        public async Task<Trip> SaveAsync(Trip domainObject)
        {
            var result = await _tripsRepository.SaveAsync(domainObject);
            return result;
        }

        public async Task<IEnumerable<Trip>> SearchAsync(TripSearchPredicate predicate)
        {
            var results = await _tripsRepository.SearchAsync(predicate);
            return results;
        }
    }
}
