using Carpool.Domain.DomainObjects;
using Carpool.Application.DTOs;
using Carpool.Infrastructure.Entities;
using Infrastructure.Entities;

namespace Carpool.Infrastructure.Factories
{
    public static class TripReservationFactory
    {

        public static TripReservation CreateFromActive(ActiveTripReservationEntity entity)
        {
            var reservation = new TripReservation(entity.Id, entity.ReservationDate)
            {
                TripId = entity.TripId,
                Status = entity.Status,
                UserId = entity.UserId,
                Seats = entity.Seats,
                MessageId = entity.MessageId
            };
            return reservation;
        }

        public static TripReservationViewDto CreateView(ActiveTripEntity trip, ActiveTripReservationEntity reservation)
        {
            return new TripReservationViewDto
            {
                Id = reservation.Id,
                TripId = trip.Id,
                DriverName = trip.Driver?.Info?.FirstName ?? "Unknown",
                Seats = reservation.Seats
            };
        }
    }
}
