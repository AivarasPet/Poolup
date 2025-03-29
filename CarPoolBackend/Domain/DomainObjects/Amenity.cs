using Carpool.Domain.Enum;

namespace Carpool.Domain.DomainObjects
{
    public class Amenity
    {
        public Amenities Id { get; set; }
        public required string Name { get; set; }
        public bool IsBoolean { get; set; }
        public required List<AmenityValue> Values { get; set; }
    }
}
