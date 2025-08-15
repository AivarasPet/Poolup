using Carpool.Infrastructure.Entities;
using Carpool.Domain.Enum;

namespace Infrastructure.Entities
{
    public class ArchivedTripAmenityEntity
    {
        public int TripId { get; set; }
        public Amenities Amenity { get; set; }
        
        public ArchivedTripEntity Trip { get; set; } = null!;
    }
}