using Carpool.Domain.Enum;

namespace Carpool.Infrastructure.Entities
{
    public class AmenityEntity
    {
        public byte Id { get; set; }
        public string Name { get; set; } = string.Empty; // e.g., "Pets Allowed", "Gender Preference"
        public bool IsBoolean { get; set; }
        public List<AmenityValueEntity> Values { get; set; } = new();
    }
}
