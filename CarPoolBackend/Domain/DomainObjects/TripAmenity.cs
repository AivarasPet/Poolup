namespace Carpool.Domain.DomainObjects
{
    public class TripAmenity
    {
        public int AmenityId { get; set; }
        public int AmenityValueId { get; set; }
        public byte Value { get; set; }
        public string? Name { get; set; }
        public string? ValueName { get; set; }
        public bool IsBoolean { get; set; }
    }
}
