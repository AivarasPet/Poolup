using Carpool.Application.DTOs;
using Carpool.Domain.Enum;

namespace CarPool.Api.DTOs.TripReservation
{
    public class TripReservationDto
    {
        public int Id { get; set; }
        public TripInfoDto Trip { get; set; } = new();
        public int Seats { get; set; }
        public string? Message { get; set; }
        public ReservationStatus Status { get; set; }
        public UserPreviewDto Driver { get; set; } = new(0, new UserInfoDto { FirstName = "", LastName = "", BirthDate = DateTime.MinValue }, new UserRatingDto());
        public DateTime CreatedAt { get; set; }
    }
}
