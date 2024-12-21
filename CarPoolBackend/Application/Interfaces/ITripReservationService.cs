using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;

namespace Carpool.Application.Interfaces
{
    public interface ITripReservationService
    {
        public Task<IEnumerable<TripReservation>> SearchAsync(
            TripReservationSearchPredicate predicate
        );
        public Task<TripReservation> SaveAsync(TripReservation domainObject);
        public Task UpdateStatus(TripReservationStatueUpdate tripStatusUpdate);
        public Task<TripReservation> GetByIdAsync(int id);
    }
}
