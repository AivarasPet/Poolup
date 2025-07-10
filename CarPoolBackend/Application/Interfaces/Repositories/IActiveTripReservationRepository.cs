using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Filters;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface IActiveTripReservationRepository
    {
        Task<TripReservation> SaveAsync(TripReservation domainObject);
        Task<TripReservation?> GetByIdAsync(int id);
        Task<IEnumerable<TripReservation>> SearchAsync(TripReservationFilter predicate);
        Task<TripReservationViewDto?> GetViewByIdAsync(int id);
        Task<TripReservation?> GetMostRecentValidReservationForConversationAsync(int conversationId, int userId);
    }
}