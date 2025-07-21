using Carpool.Domain.Dto;

namespace Carpool.Domain.Dto.Trips
{
    public record struct TripLocationDto
    {
        public int Id { get; init; }
        public string? Name { get; init; }
        public CoordinatesDto Coordinates { get; init; }
    }
}
