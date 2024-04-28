using Carpool.Domain.DomainObjects;
using Infrastructure.Entities;

namespace Carpool.Infrastructure.Factories
{
    public static class TripFactory
    {
        public static Trip Create(TripEntity entity)
        {
            return new Trip(entity.Id, entity.CreationDate) 
            { 
                DestinationCity = entity.DestinationCity, 
                OriginCity = entity.OriginCity,
                DepartureDate = entity.DepartureDate,
                Description = entity.Description,
                DestinationAddress = entity.DestinationAddress,
                DestinationLatitude = entity.DestinationLatitude,
                DestinationLongitude = entity.DestinationLongitude,
                DriverId = entity.DriverId,
                CreationDate = entity.CreationDate,
                CarId = entity.CarId,
                BaggageAllowed = entity.BaggageAllowed,
                ConversationsAllowed = entity.ConversationsAllowed,
                GenderAmenity = entity.GenderAmenity,
                IsMusicPlayed = entity.IsMusicPlayed,
                OriginAddress = entity.OriginAddress,
                OriginLatitude = entity.OriginLatitude,
                OriginLongitude = entity.OriginLongitude,
                PetsAllowed = entity.PetsAllowed,
                PickupRadiusInMeters = entity.PickupRadiusInMeters,
                Price = entity.Price,
                SmokingAllowed = entity.SmokingAllowed,
                Status = entity.Status,
                TakenSeats = entity.TakenSeats,
                TotalSeats = entity.TotalSeats,
            };
        }
    }
}
