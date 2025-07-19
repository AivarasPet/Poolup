using System.ComponentModel.DataAnnotations;

namespace CarPool.Api.DTOs.TripReservation
{
    public class TripReservationSaveDto
    {
        public int Id { get; set; }
        [Range(1, Int32.MaxValue)]
        public int TripId { get; set; }
        [Range(1, 4)]
        public int Seats { get; set; }
        public string? Message { get; set; }
    }
}
