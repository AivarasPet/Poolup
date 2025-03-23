namespace Carpool.Domain.Filters
{
    public class TripFilter
    {
        public int? Id { get; set; }
        public int? DriverId { get; set; }
        public int? DestinationLocationId { get; set; }
        public int? DepartureLocationId { get; set; }
    }
}
