namespace CarPool.Api.DTOs.Trip
{
    public class TripSaveDto
    {
        public int? Id { get; set; }
        public string? Description { get; set; }
        public DateTime DepartureDate { get; set; }
    }
}