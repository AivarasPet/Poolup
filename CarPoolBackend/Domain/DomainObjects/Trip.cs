using Carpool.Domain.Dto;
using Carpool.Domain.Enum;
using Domain.DomainObjects;

namespace Carpool.Domain.DomainObjects
{
    public class Trip : BaseDomainObject<int>
    {
        public Trip(int driverId, int carId, List<TripAmenity> tripAmenities, List<TripLocation> tripLocations)
            : base()
        {
            TripAmenities = tripAmenities;
            TripLocations = tripLocations;
            CreationDate = DateTime.UtcNow;
            DriverId = driverId;
            CarId = carId;
        }

        public Trip(int id, List<TripAmenity> tripAmenities, List<TripLocation> tripLocations)
            : base(id) {
            TripAmenities = tripAmenities;
            TripLocations = tripLocations;
        }

        public Trip(int id, DateTime creationDate, List<TripAmenity> tripAmenities, List<TripLocation> tripLocations)
            : base(id)
        {
            TripAmenities = tripAmenities;
            TripLocations = tripLocations;
            CreationDate = creationDate;
        }

        public DateTime CreationDate { get; set; }
        public int DriverId { get; set; }
        public DateTime DepartureDate { get; set; }
        public double Price { get; set; }
        public int CarId { get; set; }
        public int TotalSeats { get; set; }
        public int TakenSeats { get; set; }
        public string? Description { get; set; }
        public TripStatus Status { get; set; }
        public string? DriverName { get; set; }
        public List<TripAmenity> TripAmenities { get; set; }
        public List<TripLocation> TripLocations { get; set; }
        public UserPreviewDto? Driver { get; set; }
        public List<UserPreviewDto>? Passengers { get; set; }
    }
}
