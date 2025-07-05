using Carpool.Infrastructure.Entities;

namespace Infrastructure.Entities
{
    public class ArchivedTripLocationEntity
    {
        public int TripId { get; set; }
        public int LocationId { get; set; }
        public byte Priority { get; set; }
        
        public ArchivedTripEntity Trip { get; set; } = null!;
        public LocationEntity Location { get; set; } = null!;
    }
}