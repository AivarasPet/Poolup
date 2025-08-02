using Carpool.Domain.Enum;

namespace CarPool.Api.DTOs.Responses
{
    public class CarResponseDto
    {
        public int Id { get; set; }
        public string LicenseNumber { get; set; } = string.Empty;
        public string Maker { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public CarColorEnum Color { get; set; }
    }
}