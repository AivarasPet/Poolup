namespace Carpool.Application.DTOs
{
    public record struct CoordinatesDto
    {
        public double Latitude { get; init; }
        public double Longitude { get; init; }
    }
}