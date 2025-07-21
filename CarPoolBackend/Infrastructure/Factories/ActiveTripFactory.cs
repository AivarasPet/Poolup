using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Dto.Trips;
using Infrastructure.Entities;

namespace Carpool.Infrastructure.Factories
{
    public static class ActiveTripFactory
    {
        public static Trip Create(ActiveTripEntity entity)
        {
            List<TripLocation> tripLocations = entity.TripLocations.Select(q => new TripLocation()
            {
                Id = q.LocationId,
                Name = q.Location.Name,
                Priority = q.Priority,
                Coordinates = new CoordinatesDto
                {
                    Latitude = q.Location.Latitude,
                    Longitude = q.Location.Longitude
                }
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

        public static TripListItemDto CreateListItem(ActiveTripEntity entity)
        {
            List<TripLocationDto> tripLocations = entity.TripLocations
                .OrderBy(q => q.Priority)
                .Select(q => new TripLocationDto()
                {
                    Id = q.LocationId,
                    Name = q.Location.Name,
                    Coordinates = new CoordinatesDto
                    {
                        Latitude = q.Location.Latitude,
                        Longitude = q.Location.Longitude
                    }
                }).ToList();

            List<AmenityDto> tripAmenities = entity.TripAmenities.Select(q => new AmenityDto()
            {
                AmenityValueId = q.AmenityValueId,
                ValueName = q.AmenityValue.Name,
                Id = q.AmenityValue.AmenityId,
                IsBoolean = q.AmenityValue.Amenity.IsBoolean,
                Value = q.AmenityValue.Value,
                Name = q.AmenityValue.Amenity.Name,
            }).ToList();

            return new TripListItemDto()
            {
                Id = entity.Id,
                Car = new CarDto()
                {
                    Id = entity.CarId,
                    Model = entity.Car!.Model,
                    Maker = entity.Car!.Maker,
                    Year = entity.Car!.Year,
                    LicenseNumber = entity.Car!.LicenseNumber,
                },
                DepartureDate = entity.DepartureDate,
                Price = entity.Price,
                TakenSeats = entity.TakenSeats,
                TotalSeats = entity.TotalSeats,
                Driver = entity.Driver?.Info != null ? new UserPreviewDto(entity.DriverId, new UserInfoDto()
                {
                    BirthDate = entity.Driver.Info.BirthDate,
                    LastName = entity.Driver.Info.LastName,
                    FirstName = entity.Driver.Info.FirstName,
                    ProfileUrl = entity.Driver.Info.ProfileUrl,
                },
                new UserRatingDto()
                {
                    Average = entity.Driver.Rating,
                    Count = entity.Driver.RatingCount,
                }) : null,
                Locations = tripLocations,
                Amenities = tripAmenities
            };
        }

        public static TripViewDto CreateView(ActiveTripEntity entity)
        {
            return new TripViewDto()
            {
                Preview = CreateListItem(entity),
                Description = entity.Description ?? "",
                Passengers = entity.Reservations != null 
                    ? entity.Reservations
                        .Where(q => q.Status == Carpool.Domain.Enum.ReservationStatus.Approved)
                        .Select(q => new UserPreviewDto(q.UserId, 
                            new UserInfoDto()
                            {
                                BirthDate = q.User!.Info!.BirthDate,
                                LastName = q.User.Info.LastName,
                                FirstName = q.User.Info.FirstName,
                                ProfileUrl = q.User.Info.ProfileUrl,
                            },
                            new UserRatingDto()
                            {
                                Average = entity.Driver!.Rating,
                                Count = entity.Driver.RatingCount,
                            }
                        )) 
                        .ToList() : new List<UserPreviewDto>() { },
            };
        }
    }
}