using Carpool.Domain.Enum;

namespace Carpool.Application.DTOs.Trips
{
    public record struct AmenityDto
    {
        public Amenities Amenity { get; set; }
        public string Name { get; set; }
    }
}
