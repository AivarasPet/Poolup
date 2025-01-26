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
        public Task<ServiceResult<TripReservation>> AddTripReservation(TripReservation domainObject);
        public Task<ServiceResult<bool>> UpdateStatus(TripReservationStatueUpdate tripStatusUpdate, int userId);
        public Task<TripReservation?> GetByIdAsync(int id);
    }
}
