using Infrastructure.Entities;

namespace Carpool.Infrastructure.Entities
{
    public class TripAmenityEntity
    {
        public int TripId { get; set; }
        public TripEntity Trip { get; set; } = null!;

        public int AmenityId { get; set; }
        public AmenityEntity Amenity { get; set; } = null!;

        public byte Value { get; set; } // Stores both Boolean (1/0) and Enum values
    }
}
