namespace Carpool.Infrastructure.Entities
{
    public class LocationEntity
    {
        public short Id { get; set; }
        public required string Name { get; set; }
        public required string FriendlyName { get; set; }
    }
}
