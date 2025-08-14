using Carpool.Application.DTOs;

namespace Carpool.Application.DTOs.Trips
{
    public record struct TripLocationDto
    {
        public int Id { get; init; }
        public string? Name { get; init; }
        public CoordinatesDto Coordinates { get; init; }
    }
}
