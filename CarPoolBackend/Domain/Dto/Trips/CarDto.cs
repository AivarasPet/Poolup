namespace Carpool.Domain.Dto.Trips
{
    public class CarDto
    {
        public int Id { get; set; }
        public required string LicenseNumber { get; set; }
        public required string Maker { get; set; }
        public string? Model { get; set; }
        public int Year { get; set; }
    }
}
