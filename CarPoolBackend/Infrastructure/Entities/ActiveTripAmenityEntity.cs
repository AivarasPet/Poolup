using Carpool.Infrastructure.Entities;
using Carpool.Domain.Enum;

namespace Infrastructure.Entities
{
    public class ActiveTripAmenityEntity
    {
        public int TripId { get; set; }
        public Amenities Amenity { get; set; }
        
        public ActiveTripEntity Trip { get; set; } = null!;
    }
}