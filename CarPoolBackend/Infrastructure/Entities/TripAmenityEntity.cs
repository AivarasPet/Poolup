using Infrastructure.Entities;

namespace Carpool.Infrastructure.Entities
{
    public class TripAmenityEntity
    {
        public int TripId { get; set; }
        public TripEntity Trip { get; set; } = null!;

        public int AmenityValueId { get; set; }
        public AmenityValueEntity AmenityValue { get; set; } = null!;
    }
}
