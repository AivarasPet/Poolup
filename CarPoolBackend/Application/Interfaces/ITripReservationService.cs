using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Filters;

namespace Carpool.Application.Interfaces
{
    public interface ITripReservationService
    {
        public Task<IEnumerable<TripReservation>> SearchAsync(
            TripReservationFilter predicate
        );
        public Task<ServiceResult<TripReservation>> AddTripReservation(TripReservation domainObject);
        public Task<ServiceResult<TripReservation>> AddTripReservationWithMessage(TripReservation domainObject, string message);
        public Task<ServiceResult<TripReservation>> UpdateStatus(TripReservationStatueUpdate tripStatusUpdate, int userId);
        public Task<TripReservationViewDto?> GetViewByIdAsync(int id);
        public Task<TripReservation?> GetMostRecentValidReservationForConversationAsync(int conversationId, int userId);
    }
}
