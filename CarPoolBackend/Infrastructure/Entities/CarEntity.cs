namespace Carpool.Infrastructure.Entities
{
    public class CarEntity
    {
        public int Id { get; set; }
        public required string Maker { get; set; }
        public required string Model { get; set; }
        public int Year { get; set; }
        public int UserId { get; set; }
    }
}
