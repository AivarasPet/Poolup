using Carpool.Domain.Enum;

namespace Carpool.Domain.DomainObjects
{
    public class TripAmenity
    {
        public int TripId { get; set; }
        public Amenities Amenity { get; set; }
    }
}
