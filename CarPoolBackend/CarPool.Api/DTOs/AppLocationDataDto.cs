using Carpool.Domain.Dto;

namespace CarPool.Api.DTOs
{
    public class AppLocationDataDto
    {
        public required LatLngDto LatLng { get; set; }
        public string? Address { get; set; }
    }
}
