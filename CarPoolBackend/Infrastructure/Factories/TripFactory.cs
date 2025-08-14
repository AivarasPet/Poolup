using Carpool.Domain.DomainObjects;
using Carpool.Application.DTOs;
using Carpool.Application.DTOs.Trips;
using Infrastructure.Entities;

namespace Carpool.Infrastructure.Factories
{
    public static class TripFactory
    {

        public static Trip CreateFromActive(ActiveTripEntity entity)
        {
            List<TripLocation> tripLocations = entity.TripLocations.Select(q => new TripLocation()
            {
                Id = q.LocationId,
                Name = q.Location.Name,
                Priority = q.Priority,
            }).ToList();

            List<TripAmenity> tripAmenities = entity.TripAmenities.Select(q => new TripAmenity()
            {
                AmenityValueId = q.AmenityValueId,
                AmenityId = q.AmenityValue.AmenityId,
                IsBoolean = q.AmenityValue.Amenity.IsBoolean,
                Value = q.AmenityValue.Value,
                Name = q.AmenityValue.Amenity.Name,
                ValueName = q.AmenityValue.Name,
            }).ToList();

            return new Trip(entity.Id, entity.CreationDate, tripAmenities, tripLocations)
            {
                DepartureDate = entity.DepartureDate,
                Description = entity.Description,
                DriverId = entity.DriverId,
                DriverName = entity.Driver?.Info?.FirstName ?? "",
                CreationDate = entity.CreationDate,
                CarId = entity.CarId,
                Price = entity.Price,
                Status = entity.Status,
                TakenSeats = entity.TakenSeats,
                TotalSeats = entity.TotalSeats,
            };
        }
    }
}
