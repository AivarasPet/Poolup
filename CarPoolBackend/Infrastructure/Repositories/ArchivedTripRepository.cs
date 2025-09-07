using AutoMapper;
using Carpool.Application.DTOs;
using Carpool.Application.DTOs.Trips;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Interfaces.Services;
using Carpool.Application.Services;
using Carpool.Domain.Enum;
using Carpool.Application.Queries;
using Infrastructure.BaseDbContexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ArchivedTripRepository : IArchivedTripRepository
    {
        private readonly CarPoolDbContext _dbContext;
        private readonly IPhotoUrlService _photoUrlService;
        private readonly IMapper _mapper;

        public ArchivedTripRepository(CarPoolDbContext dbContext, IPhotoUrlService photoUrlService, IMapper mapper)
        {
            _dbContext = dbContext;
            _photoUrlService = photoUrlService;
            _mapper = mapper;
        }

        public async Task<List<UserTripServiceDto>> GetUserArchivedTripsAsync(int userId)
        {
            // Get trips where user was driver
            var driverTrips = await _dbContext.ArchivedTrip
                .AsNoTracking()
                .Include(t => t.TripLocations)
                .ThenInclude(tl => tl.Location)
                .Include(t => t.Driver)
                .ThenInclude(d => d!.Info)
                .Include(t => t.Car)
                .Include(t => t.TripAmenities)
                .Where(t => t.DriverId == userId)
                .Select(t => new UserTripServiceDto
                {
                    TripId = t.Id,
                    DepartureDate = t.DepartureDate,
                    Driver = t.Driver!.Info != null ? new UserPreviewServiceDto(t.DriverId, new UserInfoServiceDto()
                    {
                        BirthDate = t.Driver.Info.BirthDate,
                        LastName = t.Driver.Info.LastName,
                        FirstName = t.Driver.Info.FirstName,
                        ProfileUrl = _photoUrlService.TransformPhotoUrl(t.Driver.Info.ProfileUrl, t.DriverId),
                    },
                    new UserRatingServiceDto()
                    {
                        Average = t.Driver.Rating,
                        Count = t.Driver.RatingCount,
                    }) : null,
                    Price = t.Price,
                    TotalSeats = t.TotalSeats,
                    TakenSeats = t.TakenSeats,
                    Locations = t.TripLocations
                        .OrderBy(tl => tl.Priority)
                        .Select(tl => new TripLocationServiceDto()
                        {
                            Id = tl.LocationId,
                            Name = tl.Location.Name,
                            Coordinates = new CoordinatesServiceDto
                            {
                                Latitude = tl.Location.Latitude,
                                Longitude = tl.Location.Longitude
                            }
                        }).ToList(),
                    Car = new TripCarDto
                    {
                        Id = t.Car!.Id,
                        LicenseNumber = t.Car.LicenseNumber,
                        Maker = t.Car.Maker,
                        Model = t.Car.Model,
                        Year = t.Car.Year,
                        Color = t.Car.Color
                    },
                    Amenities = t.TripAmenities.Select(ta => ta.Amenity).ToList(),
                    IsDriver = true,
                    ReservationId = null,
                    ReservedSeats = null,
                    ReservationStatus = null
                })
                .ToListAsync();

            // Get trips where user was passenger (had approved reservation)
            var passengerTrips = await _dbContext.ArchivedTripReservation
                .AsNoTracking()
                .Include(r => r.Trip)
                .ThenInclude(t => t.TripLocations)
                .ThenInclude(tl => tl.Location)
                .Include(r => r.Trip)
                .ThenInclude(t => t.Driver)
                .ThenInclude(d => d!.Info)
                .Include(r => r.Trip)
                .ThenInclude(t => t.Car)
                .Include(r => r.Trip)
                .ThenInclude(t => t.TripAmenities)
                .Where(r => r.UserId == userId && r.Status == ReservationStatus.Approved)
                .Select(r => new UserTripServiceDto
                {
                    TripId = r.Trip.Id,
                    DepartureDate = r.Trip.DepartureDate,
                    Driver = r.Trip.Driver!.Info != null ? new UserPreviewServiceDto(r.Trip.DriverId, new UserInfoServiceDto()
                    {
                        BirthDate = r.Trip.Driver.Info.BirthDate,
                        LastName = r.Trip.Driver.Info.LastName,
                        FirstName = r.Trip.Driver.Info.FirstName,
                        ProfileUrl = _photoUrlService.TransformPhotoUrl(r.Trip.Driver.Info.ProfileUrl, r.Trip.DriverId),
                    },
                    new UserRatingServiceDto()
                    {
                        Average = r.Trip.Driver.Rating,
                        Count = r.Trip.Driver.RatingCount,
                    }) : null,
                    Price = r.Trip.Price,
                    TotalSeats = r.Trip.TotalSeats,
                    TakenSeats = r.Trip.TakenSeats,
                    Locations = r.Trip.TripLocations
                        .OrderBy(tl => tl.Priority)
                        .Select(tl => new TripLocationServiceDto()
                        {
                            Id = tl.LocationId,
                            Name = tl.Location.Name,
                            Coordinates = new CoordinatesServiceDto
                            {
                                Latitude = tl.Location.Latitude,
                                Longitude = tl.Location.Longitude
                            }
                        }).ToList(),
                    Car = new TripCarDto
                    {
                        Id = r.Trip.Car!.Id,
                        LicenseNumber = r.Trip.Car.LicenseNumber,
                        Maker = r.Trip.Car.Maker,
                        Model = r.Trip.Car.Model,
                        Year = r.Trip.Car.Year,
                        Color = r.Trip.Car.Color
                    },
                    Amenities = r.Trip.TripAmenities.Select(ta => ta.Amenity).ToList(),
                    IsDriver = false,
                    ReservationId = r.Id,
                    ReservedSeats = r.Seats,
                    ReservationStatus = r.Status
                })
                .ToListAsync();

            // Combine and sort by departure date (most recent first)
            return driverTrips
                .Concat(passengerTrips)
                .OrderByDescending(t => t.DepartureDate)
                .ToList();
        }

        public async Task<PagedListDto<UserTripServiceDto>> GetUserArchivedTripsPagedAsync(GetArchivedTripsQuery query)
        {
            // For now, use the existing method and apply pagination in memory
            // In a real implementation, you might want to implement true database pagination
            var allTrips = await GetUserArchivedTripsAsync(query.UserId);
            var totalCount = allTrips.Count();

            var pagedTrips = allTrips
                .Skip((query.CurrentPage - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToList();

            var totalPages = (int)Math.Ceiling((double)totalCount / query.PageSize);

            return new PagedListDto<UserTripServiceDto>
            {
                CurrentPage = query.CurrentPage,
                PageSize = pagedTrips.Count,
                TotalCount = totalCount,
                TotalPages = totalPages,
                Items = pagedTrips
            };
        }

        public async Task<TripViewDto?> GetViewByIdAsync(int id, int currentUserId)
        {
            var entity = await _dbContext.ArchivedTrip
                .AsNoTracking()
                .Include(t => t.TripLocations)
                .ThenInclude(tl => tl.Location)
                .Include(t => t.Driver)
                .ThenInclude(d => d!.Info)
                .Include(t => t.Car)
                .Include(t => t.TripAmenities)
                .Include(t => t.Reservations)
                .ThenInclude(r => r.User)
                .ThenInclude(u => u!.Info)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (entity == null)
            {
                return null;
            }

            // Create TripListItemDto (Preview)
            var preview = new TripListItemDto()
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
                Driver = entity.Driver?.Info != null
                    ? new UserPreviewDto(
                        entity.DriverId,
                        new UserInfoDto(
                            entity.Driver.Info.FirstName,
                            entity.Driver.Info.LastName,
                            _photoUrlService.TransformPhotoUrl(entity.Driver.Info.ProfileUrl, entity.DriverId),
                            entity.Driver.Info.BirthDate
                        ),
                        new UserRatingDto(entity.Driver!.Rating, entity.Driver.RatingCount)
                    )
                    : null,
                Locations = entity.TripLocations
                    .OrderBy(tl => tl.Priority)
                    .Select(tl => new TripLocationDto(
                        tl.LocationId,
                        tl.Location.Name,
                        new CoordinatesDto(tl.Location.Latitude, tl.Location.Longitude)
                    ))
                    .ToList(),
                Amenities = entity.TripAmenities.Select(ta => ta.Amenity).ToList(),
                IsMine = entity.DriverId == currentUserId,
            };

            // Create passengers list from approved reservations
            var passengers = entity.Reservations?.Where(r => r.Status == ReservationStatus.Approved)
                .Select(r => new UserPreviewDto(
                    r.UserId,
                    new UserInfoDto(
                        r.User.Info!.FirstName,
                        r.User.Info!.LastName,
                        _photoUrlService.TransformPhotoUrl(r.User.Info!.ProfileUrl, r.UserId),
                        r.User.Info!.BirthDate
                    ),
                    new UserRatingDto(r.User!.Rating, r.User.RatingCount)
                ))
                .ToList() ?? [];

            return new TripViewDto()
            {
                Preview = preview,
                Description = entity.Description ?? "",
                Passengers = passengers
            };
        }
    }
}