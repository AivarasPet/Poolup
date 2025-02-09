using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Filters;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface ITripReservationRepository
    {
        public Task<IEnumerable<TripReservation>> SearchAsync(
            TripReservationFilter predicate
        );
        public Task<TripReservation> SaveAsync(TripReservation domainObject);
        public Task<TripReservation> GetByIdAsync(int id);
        public Task<TripReservationViewDto?> GetViewByIdAsync(int id);
    }
}
