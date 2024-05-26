using Carpool.Domain.DomainObjects;
using Carpool.Infrastructure.Entities;

namespace Carpool.Infrastructure.Factories
{
    public static class TripReservationFactory
    {
        public static TripReservation Create(TripReservationEntity entity)
        {
            return new TripReservation(entity.Id, entity.ReservationDate)
            {
                DestinationCity = entity.DestinationCity,
                OriginCity = entity.OriginCity,
                Status = entity.Status,
                DriverId = entity.DriverId,
                UserDestinationAddress = entity.UserDestinationAddress,
                UserDestinationLatitude = entity.UserDestinationLatitude,
                UserDestinationLongitude = entity.UserDestinationLongitude,
                UserOriginAddress = entity.UserOriginAddress,
                UserOriginLatitude = entity.UserOriginLatitude,
                UserOriginLongitude = entity.UserOriginLongitude,  
                WillDropOffUser = entity.WillDropOffUser,
                WillPickUpUser = entity.WillPickUpUser,
                Seats = entity.Seats,
                UserId = entity.UserId,
                TripId = entity.TripId,
            };
        }

    }
}
