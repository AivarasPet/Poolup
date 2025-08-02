namespace Carpool.Application.DTOs
{
    public class TripReservationViewServiceDto
    {
        public int Id { get; set; }
        public int TripId { get; set; }
        public required string DriverName { get; set; }
        public int Seats { get; set; }
        // TODO: Add more properties
    }
}