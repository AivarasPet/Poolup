namespace Carpool.Application.DTOs.Trips
{
    public record class TripLocationDto(int Id, string City, CoordinatesDto Coordinates);
}
