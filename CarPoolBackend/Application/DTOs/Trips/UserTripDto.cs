using Carpool.Domain.Enum;

namespace Carpool.Application.DTOs.Trips
{
    public record UserTripDto
    {
        public int TripId { get; set; }
        public DateTime DepartureDate { get; set; }
        public UserPreviewDto? Driver { get; set; }
        public double Price { get; set; }
        public int TotalSeats { get; set; }
        public int TakenSeats { get; set; }
        public required List<TripLocationDto> Locations { get; init; }
        
        // User-specific fields
        public bool IsDriver { get; set; }
        public int? ReservationId { get; set; } // null if user is driver
        public int? ReservedSeats { get; set; } // null if user is driver
        public ReservationStatus? ReservationStatus { get; set; } // null if user is driver
    }
}