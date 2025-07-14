using System.ComponentModel.DataAnnotations;
using Carpool.Domain.Enum;

namespace CarPool.Api.DTOs.Car
{
    public class CarSaveDto
    {
        [Required]
        [MinLength(2)]
        public required string LicenseNumber { get; set; }

        [Required]
        [MinLength(1)]
        public required string Maker { get; set; }

        [MinLength(1)]
        public required string? Model { get; set; }

        [Range(1900, 2026, ErrorMessage = "Year must be between 1900 and 2026.")]
        public int Year { get; set; }
        
        public CarColorEnum Color { get; set; }
    }
}
