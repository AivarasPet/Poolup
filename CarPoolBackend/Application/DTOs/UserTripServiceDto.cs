using Carpool.Domain.Enum;

namespace Carpool.Application.DTOs
{
    public record UserTripServiceDto
    {
        public int TripId { get; set; }
        public DateTime DepartureDate { get; set; }
        public UserPreviewServiceDto? Driver { get; set; }
        public double Price { get; set; }
        public int TotalSeats { get; set; }
        public int TakenSeats { get; set; }
        public required List<TripLocationServiceDto> Locations { get; init; }
        public required TripCarDto Car { get; init; }
        public required List<Amenities> Amenities { get; init; }
        
        // User-specific fields
        public bool IsDriver { get; set; }
        public int? ReservationId { get; set; } // null if user is driver
        public int? ReservedSeats { get; set; } // null if user is driver
        public ReservationStatus? ReservationStatus { get; set; } // null if user is driver
    }
}