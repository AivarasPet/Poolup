using Carpool.Domain.Enum;

namespace CarPool.Api.DTOs.TripReservation
{
    // Used for /trip-reservations/by-trip/{tripId}
    // Corresponds to Flutter TripReservation class
    public class SimpleTripReservationDto
    {
        public int Id { get; set; }
        public int Seats { get; set; }
        public ReservationStatus Status { get; set; }
    }
}
