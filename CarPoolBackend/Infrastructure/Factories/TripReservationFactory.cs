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
                Status = entity.Status,
                Seats = entity.Seats,
                UserId = entity.UserId,
                TripId = entity.TripId,
            };
        }
    }
}
