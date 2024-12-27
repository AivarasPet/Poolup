using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;

namespace Carpool.Application.Interfaces
{
    public interface ITripReservationService
    {
        public Task<IEnumerable<TripReservation>> SearchAsync(
            TripReservationFilter predicate
        );
        public Task<ServiceResult<TripReservation>> SaveAsync(TripReservation domainObject);
        public Task<ServiceResult<bool>> UpdateStatus(TripReservationStatueUpdate tripStatusUpdate);
        public Task<TripReservation?> GetByIdAsync(int id);
    }
}
