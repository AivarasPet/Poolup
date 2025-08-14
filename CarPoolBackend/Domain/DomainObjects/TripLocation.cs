namespace Carpool.Domain.DomainObjects
{
    public class TripLocation
    {
        public int Id { get; set; }
        public byte Priority { get; set; }
        public string? Name { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}
