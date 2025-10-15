using Carpool.Application.DTOs;
using Carpool.Domain.DomainObjects;
using Carpool.Application.Queries;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface IActiveTripReservationRepository
    {
        Task<TripReservation> SaveAsync(TripReservation domainObject);
        Task<TripReservation?> GetByIdAsync(int id);
        Task<IEnumerable<TripReservation>> SearchAsync(GetTripReservationsQuery predicate);
        Task<TripReservationViewServiceDto?> GetViewByIdAsync(int id);
        Task<IEnumerable<TripReservation>> GetMostRecentValidReservationForConversationAsync(int conversationId, int userId);
    }
}