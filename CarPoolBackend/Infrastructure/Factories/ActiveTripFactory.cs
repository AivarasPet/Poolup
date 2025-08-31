using Carpool.Application.DTOs;
using Carpool.Application.DTOs.Trips;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum;
using Infrastructure.Entities;

namespace Carpool.Infrastructure.Factories
{
    public static class ActiveTripFactory
    {
        public static Trip Create(ActiveTripEntity entity)
        {
            List<TripLocation> tripLocations = entity
                .TripLocations.Select(q => new TripLocation()
                {
                    Id = q.LocationId,
                    Name = q.Location.Name,
                    Priority = q.Priority,
                    Latitude = q.Location.Latitude,
                    Longitude = q.Location.Longitude,
                })
                .ToList();

            List<TripAmenity> tripAmenities = entity
                .TripAmenities.Select(q => new TripAmenity()
                {
                    TripId = entity.Id,
                    Amenity = q.Amenity,
                })
                .ToList();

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

        public static TripListItemDto CreateListItem(ActiveTripEntity entity, int currentUserId)
        {
            List<TripLocationDto> tripLocations = entity
                .TripLocations.OrderBy(q => q.Priority)
                .Select(q => new TripLocationDto(
                    q.LocationId,
                    q.Location.Name,
                    new CoordinatesDto(q.Location.Latitude, q.Location.Longitude)
                ))
                .ToList();

            List<Amenities> tripAmenities = entity.TripAmenities.Select(q => q.Amenity).ToList();

            return new TripListItemDto()
            {
                Id = entity.Id,
                Car = new TripCarDto()
                {
                    Id = entity.CarId,
                    Model = entity.Car!.Model,
                    Maker = entity.Car!.Maker,
                    Year = entity.Car!.Year,
                    LicenseNumber = entity.Car!.LicenseNumber,
                    Color = entity.Car!.Color,
                },
                DepartureDate = entity.DepartureDate,
                Price = entity.Price,
                TakenSeats = entity.TakenSeats,
                TotalSeats = entity.TotalSeats,
                Driver =
                    entity.Driver?.Info != null
                        ? new UserPreviewDto(
                            entity.DriverId,
                            new UserInfoDto(
                                entity.Driver.Info.FirstName,
                                entity.Driver.Info.LastName,
                                entity.Driver.Info.ProfileUrl,
                                entity.Driver.Info.BirthDate
                            ),
                            new UserRatingDto(entity.Driver!.Rating, entity.Driver.RatingCount)
                        )
                        : null,
                Locations = tripLocations,
                Amenities = tripAmenities,
                IsMine = entity.DriverId == currentUserId,
            };
        }

        public static TripViewDto CreateView(ActiveTripEntity entity, int currentUserId)
        {
            return new TripViewDto()
            {
                Preview = CreateListItem(entity, currentUserId),
                Description = entity.Description ?? "",
                Passengers =
                    entity.Reservations != null
                        ? entity
                            .Reservations.Where(q => q.Status == ReservationStatus.Approved)
                            .Select(q => new UserPreviewDto(
                                q.UserId,
                                new UserInfoDto(
                                    q.User.Info!.FirstName,
                                    q.User.Info!.LastName,
                                    q.User.Info!.ProfileUrl,
                                    q.User.Info!.BirthDate
                                ),
                                new UserRatingDto(q.User!.Rating, q.User.RatingCount)
                            ))
                            .ToList()
                        : [],
            };
        }
    }
}
