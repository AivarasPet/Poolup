using System.ComponentModel.DataAnnotations;

namespace CarPool.Api.DTOs.Trip
{
    public class AmenityTripSaveDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "AmenityValueId must be greater than 0.")]
        public int AmenityValueId { get; set; } 
    }
}
