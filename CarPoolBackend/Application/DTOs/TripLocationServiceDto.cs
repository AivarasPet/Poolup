namespace Carpool.Application.DTOs
{
    public record struct TripLocationServiceDto
    {
        public int Id { get; init; }
        public string? Name { get; init; }
        public CoordinatesServiceDto Coordinates { get; init; }
    }
}