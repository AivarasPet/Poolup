using Carpool.Application.DTOs.Trips;
using Carpool.Domain.Enum;

namespace CarPool.Api.DTOs.TripReservation
{
    // ChatReservation - used for GET /conversations/{conversationId}/most-recent-valid-reservation
    public class MostRecentValidReservationDto
    {
        public int Id { get; set; }
        public int Seats { get; set; }
        public int TripId { get; set; }
        public ReservationStatus Status { get; set; }
        public DateTime DepartureDate { get; set; }
        public List<TripLocationDto> Locations { get; set; } = new();
        public bool IsMine { get; set; }
    }

    public class PendingReservationsListDto
    {
        public List<MostRecentValidReservationDto> Reservations { get; set; } = new();
    }
}