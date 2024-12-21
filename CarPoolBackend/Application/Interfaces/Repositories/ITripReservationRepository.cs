using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface ITripReservationRepository
    {
        public Task<IEnumerable<TripReservation>> SearchAsync(
            TripReservationSearchPredicate predicate
        );
        public Task<TripReservation> SaveAsync(TripReservation domainObject);
        public Task<TripReservation> GetByIdAsync(int id);
    }
}
