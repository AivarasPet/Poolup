using Carpool.Domain.Enum;

namespace Carpool.Infrastructure.Entities
{
    public class CarEntity
    {
        public required int Id { get; set; }
        public required string LicenseNumber { get; set; }
        public required string Maker { get; set; }
        public string? Model { get; set; }
        public required int Year { get; set; }
        public CarColorEnum Color { get; set; }
        public required int UserId { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
