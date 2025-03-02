namespace Carpool.Domain.Dto
{
    public class LocationDto
    {
        public short Id { get; set; }
        public required string Name { get; set; }
        public required string FriendlyName { get; set; }
    }
}
