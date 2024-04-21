namespace CarPool.Api.DTOs
{
    public class TripDto
    {
        public int Id { get; set; }
        public string? Message { get; set; }
        public DateTimeOffset CreationDate { get; set; }
    }
}