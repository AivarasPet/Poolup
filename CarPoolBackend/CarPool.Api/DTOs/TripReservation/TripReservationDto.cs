using Carpool.Application.DTOs;
using Carpool.Domain.Enum;

namespace CarPool.Api.DTOs.TripReservation
{
    public record TripReservationDto(
        int Id,
        TripInfoDto Trip,
        int Seats,
        string? Message,
        ReservationStatus Status,
        UserPreviewDto Driver,
        DateTime CreatedAt
    );
}
