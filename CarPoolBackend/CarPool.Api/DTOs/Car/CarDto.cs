using Carpool.Domain.Enum;

namespace CarPool.Api.DTOs.Car
{
    public class CarDto
    {
        public required int Id { get; set; }
        public required string LicenseNumber { get; set; }
        public required string Maker { get; set; }
        public required string? Model { get; set; }
        public required int Year { get; set; }
        public CarColorEnum Color { get; set; }
    }
}
