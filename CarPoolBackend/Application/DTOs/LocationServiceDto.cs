namespace Carpool.Application.DTOs
{
    public class LocationServiceDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public CoordinatesServiceDto? Coordinates { get; set; }
    }
}