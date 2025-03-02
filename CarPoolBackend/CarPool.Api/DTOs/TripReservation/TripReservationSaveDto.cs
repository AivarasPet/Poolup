namespace CarPool.Api.DTOs.TripReservation
{
    public class TripReservationSaveDto
    {
        public int? Id { get; set; }
        public int TripId { get; set; }
        public int Seats { get; set; }
        public bool WillPickUpUser { get; set; }
        public bool WillDropOffUser { get; set; }
    }
}
