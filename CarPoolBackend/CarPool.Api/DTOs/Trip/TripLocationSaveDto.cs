using System.ComponentModel.DataAnnotations;

namespace CarPool.Api.DTOs.Trip
{
    public class TripLocationSaveDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "LocationId must be greater than 0.")]
        public int LocationId { get; set; }
    }
}
