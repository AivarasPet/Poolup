namespace Carpool.Infrastructure.Entities
{
    public class AmenityEntity
    {
        // TODO: this can be byte
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // e.g., "Pets Allowed", "Gender Preference"
        public bool IsBoolean { get; set; }
        public List<AmenityValueEntity> Values { get; set; } = new();
    }
}
