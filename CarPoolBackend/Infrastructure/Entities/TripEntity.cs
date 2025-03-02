using Carpool.Domain.Enum;
using Carpool.Infrastructure.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Entities
{
    public class TripEntity
    {
        public int Id { get; set; }
        public int DriverId { get; set; }
        public DateTime CreationDate { get; set; }
        public short DepartureLocationId { get; set; }
        [ForeignKey("DepartureLocationId")]
        public LocationEntity? DepartureLocation { get; set; }
        public short DestinationLocationId { get; set; }
        [ForeignKey("DestinationLocationId")]
        public LocationEntity? DestinationLocation { get; set; }
        public DateTime DepartureDate { get; set; }
        public double Price { get; set; }
        public int? CarId { get; set; }
        public int TotalSeats { get; set; }
        public int TakenSeats { get; set; }
        public string? Description { get; set; }
        public TripStatus Status { get; set; }

        // Amenities
        public GenderAmenity GenderAmenity { get; set; }
        public bool PetsAllowed { get; set; }
        public bool IsMusicPlayed { get; set; }
        public bool BaggageAllowed { get; set; }
        public bool SmokingAllowed { get; set; }
        public bool ConversationsAllowed { get; set; }

        public UserEntity? Driver { get; set; }
    }
}
