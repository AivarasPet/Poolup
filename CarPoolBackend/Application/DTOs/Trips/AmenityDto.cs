namespace Carpool.Application.DTOs.Trips
{
    public record struct AmenityDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public byte Value { get; set; }
        public bool IsBoolean { get; set; }
        public string? ValueName { get; set; }
        public int AmenityValueId { get; set; }
    }
}
