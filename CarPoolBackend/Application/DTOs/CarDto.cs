namespace Carpool.Application.DTOs
{
    public class TripCarDto
    {
        public int Id { get; set; }
        public required string LicenseNumber { get; set; }
        public required string Maker { get; set; }
        public string? Model { get; set; }
        public int Year { get; set; }
        public int Color { get; set; }
    }
}