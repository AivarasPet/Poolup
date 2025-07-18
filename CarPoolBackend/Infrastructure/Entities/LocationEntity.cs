namespace Carpool.Infrastructure.Entities
{
    public class LocationEntity
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string FriendlyName { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}
