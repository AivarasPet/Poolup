using Carpool.Domain.Enum;

namespace CarPool.Api.DTOs.Trip
{
    public class TripSaveDto
    {
        public int? Id { get; set; }
        public string? Description { get; set; }
        public DateTime CreationDate { get; set; }
        public int DriverId { get; set; }
        public required string OriginCity { get; set; }
        public required string DestinationCity { get; set; }
        public required AppLocationDataDto OriginLocation { get; set; }
        public required AppLocationDataDto DestinationLocation { get; set; }
        public DateTime DepartureDate { get; set; }
        public double Price { get; set; }
        public int CarId { get; set; }
        public int TotalSeats { get; set; }
        public int TakenSeats { get; set; }
        public int PickupRadiusInMeters { get; set; }
        public TripStatus Status { get; set; }

        // Amenities
        public GenderAmenity GenderAmenity { get; set; }
        public bool PetsAllowed { get; set; }
        public bool IsMusicPlayed { get; set; }
        public bool BaggageAllowed { get; set; }
        public bool SmokingAllowed { get; set; }
        public bool ConversationsAllowed { get; set; }
    }
}
