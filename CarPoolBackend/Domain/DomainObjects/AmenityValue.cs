namespace Carpool.Domain.DomainObjects
{
    public class AmenityValue
    {
        public int Id { get; set; }
        public byte Value { get; set; }
        public required string Name { get; set; }
    }
}
