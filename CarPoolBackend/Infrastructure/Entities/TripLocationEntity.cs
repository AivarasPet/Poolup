using Infrastructure.Entities;

namespace Carpool.Infrastructure.Entities
{
    public class TripLocationEntity
    {
        public int TripId { get; set; }
        public TripEntity Trip { get; set; } = null!;

        public int LocationId { get; set; }
        public LocationEntity Location { get; set; } = null!;
        public byte Priority { get; set; }
    }
}
