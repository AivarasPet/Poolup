using System.ComponentModel.DataAnnotations;
using Carpool.Domain.Enum;

namespace Carpool.Application.DTOs
{
    public class SaveCarCommand
    {
        public int UserId { get; set; }
        
        [Required]
        [StringLength(20)]
        public string LicenseNumber { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string Maker { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string Model { get; set; } = string.Empty;
        
        [Range(1900, 2100)]
        public int Year { get; set; }
        
        public CarColorEnum Color { get; set; }
    }
}