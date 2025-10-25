using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Application.DTOs;
using Carpool.Application.Queries;

namespace Carpool.Application.Interfaces
{
    public interface ITripReservationService
    {
        public Task<ServiceResult<TripReservation>> AddTripReservation(TripReservation domainObject);
        public Task<ServiceResult<TripReservation>> UpdateStatus(TripReservationStatueUpdate tripStatusUpdate, int userId);
        public Task<TripReservation?> GetMostRecentValidReservationForConversationAsync(int conversationId, int userId);

        Task<TripReservation?> GetUserReservationForTripAsync(int tripId, int userId);
        Task ExpireReservationsForUserAsync(int userId);
        Task ExpireReservationsForTripAsync(int tripId);
    }
}
