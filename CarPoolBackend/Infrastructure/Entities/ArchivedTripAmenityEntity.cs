using Carpool.Infrastructure.Entities;

namespace Infrastructure.Entities
{
    public class ArchivedTripAmenityEntity
    {
        public int TripId { get; set; }
        public int AmenityValueId { get; set; }
        
        public ArchivedTripEntity Trip { get; set; } = null!;
        public AmenityValueEntity AmenityValue { get; set; } = null!;
    }
}