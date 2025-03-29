namespace Carpool.Infrastructure.Entities
{
    public class AmenityValueEntity
    {
        public int Id { get; set; }
        public byte AmenityId { get; set; }
        public AmenityEntity Amenity { get; set; } = null!;

        public byte Value { get; set; } // Stores the actual value
        public string Name { get; set; } = string.Empty; // Name for UI (e.g., "Men", "Women", "All", "Yes", "No")
    }
}
