namespace Carpool.Domain.DomainObjects
{
    public class LocationPrediction
    {
        public int Id { get; set; }
        public required string Key { get; set; }
        public required string Prediction { get; set; }
        public DateTime LastUpdate { get; set; }
    }
}
