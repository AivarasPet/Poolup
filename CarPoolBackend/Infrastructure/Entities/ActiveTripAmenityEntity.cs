using Carpool.Infrastructure.Entities;

namespace Infrastructure.Entities
{
    public class ActiveTripAmenityEntity
    {
        public int TripId { get; set; }
        public int AmenityValueId { get; set; }
        
        public ActiveTripEntity Trip { get; set; } = null!;
        public AmenityValueEntity AmenityValue { get; set; } = null!;
    }
}