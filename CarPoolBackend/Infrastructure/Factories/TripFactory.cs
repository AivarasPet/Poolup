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
                DestinationLocationId = entity.DestinationLocationId,
                DepartureLocationId = entity.DepartureLocationId,
                DepartureDate = entity.DepartureDate,
                Description = entity.Description,
                DriverId = entity.DriverId,
                CreationDate = entity.CreationDate,
                CarId = entity.CarId,
                BaggageAllowed = entity.BaggageAllowed,
                ConversationsAllowed = entity.ConversationsAllowed,
                GenderAmenity = entity.GenderAmenity,
                IsMusicPlayed = entity.IsMusicPlayed,
                PetsAllowed = entity.PetsAllowed,
                Price = entity.Price,
                SmokingAllowed = entity.SmokingAllowed,
                Status = entity.Status,
                TakenSeats = entity.TakenSeats,
                TotalSeats = entity.TotalSeats,
            };
        }
    }
}
