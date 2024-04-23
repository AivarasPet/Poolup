namespace CarPool.Api.DTOs.Car
{
    public class CarDto
    {
        public required string Maker { get; set; }
        public required string Model { get; set; }
        public int Year { get; set; }
    }
}
