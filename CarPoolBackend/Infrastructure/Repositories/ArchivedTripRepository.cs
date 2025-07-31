using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Services;
using Carpool.Domain.Dto;
using Carpool.Domain.Dto.Trips;
using Carpool.Domain.Enum;
using Infrastructure.BaseDbContexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ArchivedTripRepository : IArchivedTripRepository
    {
        private readonly CarPoolDbContext _dbContext;
        private readonly IPhotoUrlService _photoUrlService;

        public ArchivedTripRepository(CarPoolDbContext dbContext, IPhotoUrlService photoUrlService)
        {
            _dbContext = dbContext;
            _photoUrlService = photoUrlService;
        }

        public async Task<List<UserTripDto>> GetUserArchivedTripsAsync(int userId)
        {
            // Get trips where user was driver
            var driverTrips = await _dbContext.ArchivedTrip
                .AsNoTracking()
                .Include(t => t.TripLocations)
                .ThenInclude(tl => tl.Location)
                .Include(t => t.Driver)
                .ThenInclude(d => d!.Info)
                .Where(t => t.DriverId == userId)
                .Select(t => new UserTripDto
                {
                    TripId = t.Id,
                    DepartureDate = t.DepartureDate,
                    Driver = t.Driver!.Info != null ? new UserPreviewDto(t.DriverId, new UserInfoDto()
                    {
                        BirthDate = t.Driver.Info.BirthDate,
                        LastName = t.Driver.Info.LastName,
                        FirstName = t.Driver.Info.FirstName,
                        ProfileUrl = _photoUrlService.TransformPhotoUrl(t.Driver.Info.ProfileUrl, t.DriverId),
                    },
                    new UserRatingDto()
                    {
                        Average = t.Driver.Rating,
                        Count = t.Driver.RatingCount,
                    }) : null,
                    Price = t.Price,
                    TotalSeats = t.TotalSeats,
                    TakenSeats = t.TakenSeats,
                    Locations = t.TripLocations
                        .OrderBy(tl => tl.Priority)
                        .Select(tl => new TripLocationDto()
                        {
                            Id = tl.LocationId,
                            Name = tl.Location.Name,
                            Coordinates = new CoordinatesDto
                            {
                                Latitude = tl.Location.Latitude,
                                Longitude = tl.Location.Longitude
                            }
                        }).ToList(),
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
                .Where(r => r.UserId == userId && r.Status == ReservationStatus.Approved)
                .Select(r => new UserTripDto
                {
                    TripId = r.Trip.Id,
                    DepartureDate = r.Trip.DepartureDate,
                    Driver = r.Trip.Driver!.Info != null ? new UserPreviewDto(r.Trip.DriverId, new UserInfoDto()
                    {
                        BirthDate = r.Trip.Driver.Info.BirthDate,
                        LastName = r.Trip.Driver.Info.LastName,
                        FirstName = r.Trip.Driver.Info.FirstName,
                        ProfileUrl = _photoUrlService.TransformPhotoUrl(r.Trip.Driver.Info.ProfileUrl, r.Trip.DriverId),
                    },
                    new UserRatingDto()
                    {
                        Average = r.Trip.Driver.Rating,
                        Count = r.Trip.Driver.RatingCount,
                    }) : null,
                    Price = r.Trip.Price,
                    TotalSeats = r.Trip.TotalSeats,
                    TakenSeats = r.Trip.TakenSeats,
                    Locations = r.Trip.TripLocations
                        .OrderBy(tl => tl.Priority)
                        .Select(tl => new TripLocationDto()
                        {
                            Id = tl.LocationId,
                            Name = tl.Location.Name,
                            Coordinates = new CoordinatesDto
                            {
                                Latitude = tl.Location.Latitude,
                                Longitude = tl.Location.Longitude
                            }
                        }).ToList(),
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
    }
}