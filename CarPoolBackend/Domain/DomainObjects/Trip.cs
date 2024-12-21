using Carpool.Domain.Enum;
using Domain.DomainObjects;

namespace Carpool.Domain.DomainObjects
{
    public class Trip : BaseDomainObject<int>
    {
        public Trip(int driverId, int carId)
            : base()
        {
            CreationDate = DateTime.UtcNow;
            DriverId = driverId;
            CarId = carId;
        }

        public Trip(int id)
            : base(id) { }

        public Trip(int id, DateTime creationDate)
            : base(id)
        {
            CreationDate = creationDate;
        }

        public DateTime CreationDate { get; set; }
        public int DriverId { get; set; }
        public required string OriginCity { get; set; }
        public required string DestinationCity { get; set; }
        public string? OriginAddress { get; set; }
        public double OriginLatitude { get; set; }
        public double OriginLongitude { get; set; }
        public string? DestinationAddress { get; set; }
        public double DestinationLatitude { get; set; }
        public double DestinationLongitude { get; set; }
        public DateTime DepartureDate { get; set; }
        public double Price { get; set; }
        public int? CarId { get; set; }
        public int TotalSeats { get; set; }
        public int TakenSeats { get; set; }
        public int PickupRadiusInMeters { get; set; }
        public string? Description { get; set; }
        public TripStatus Status { get; set; }

        // Amenities
        public GenderAmenity GenderAmenity { get; set; }
        public bool PetsAllowed { get; set; }
        public bool IsMusicPlayed { get; set; }
        public bool BaggageAllowed { get; set; }
        public bool SmokingAllowed { get; set; }
        public bool ConversationsAllowed { get; set; }
    }
}
