namespace CarPool.Api.DTOs.Car
{
    public class CarSaveDto
    {
        public int? Id { get; set; }
        public required string Maker { get; set; }
        public required string Model { get; set; }
        public int Year { get; set; }
    }
}
