namespace Carpool.Domain.Dto
{
    public class LocationDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public CoordinatesDto Coordinates { get; set; }
    }
}
