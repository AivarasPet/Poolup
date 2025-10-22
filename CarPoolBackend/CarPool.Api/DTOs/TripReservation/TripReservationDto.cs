using Carpool.Domain.Enum;

namespace CarPool.Api.DTOs.TripReservation
{
    // TripReservation - used for GET /trip-reservations/by-trip/{tripId}
    public class TripReservationDto
    {
        public int Id { get; set; }
        public int Seats { get; set; }
        public ReservationStatus Status { get; set; }
    }
}
