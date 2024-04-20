namespace Infrastructure.Entities
{
    public class TripEntity
    {
        public int Id { get; set; }
        public DateTimeOffset CreationDate { get; set; }
        public string? Description { get; set; }
        public int UserId { get; set; }
        public UserEntity? User { get; set; }
    }
}