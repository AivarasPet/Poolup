using System.ComponentModel.DataAnnotations;

namespace Carpool.Domain.Filters
{
    public class TripFilter
    {
        public int? Id { get; set; }
        public int? DriverId { get; set; }
        public int? DestinationLocationId { get; set; }
        public int? DepartureLocationId { get; set; }
        public int CurrentPage { get; set; } = 1;
        [Range(10, 50)]
        public int PageSize { get; set; } = 10;
    }
}
