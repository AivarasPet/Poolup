using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Services;
using Carpool.Domain.DomainObjects;
using Carpool.Application.DTOs;
using Carpool.Application.DTOs.Trips;
using Carpool.Domain.Enum;
using Carpool.Application.Queries;
using Carpool.Infrastructure.Factories;
using Infrastructure.BaseDbContexts;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ActiveTripRepository : IActiveTripRepository
    {
        private readonly CarPoolDbContext _dbContext;
        private readonly IPhotoUrlService _photoUrlService;

        public ActiveTripRepository(CarPoolDbContext dbContext, IPhotoUrlService photoUrlService)
        {
            _dbContext = dbContext;
            _photoUrlService = photoUrlService;
        }

        public async Task<Trip?> GetByIdAsync(int id)
        {
            var entity = await _dbContext.ActiveTrip
                   .Include(q => q.TripLocations)
                   .ThenInclude(q => q.Location)
                   .Include(q => q.Driver)
                   .ThenInclude(q => q!.Info)
                   .Include(q => q.TripAmenities)
                   .ThenInclude(q => q.AmenityValue)
                   .ThenInclude(q => q.Amenity)
                   .FirstOrDefaultAsync(q => q.Id == id);

            if (entity == null)
            {
                return null;
            }

            return ActiveTripFactory.Create(entity);
        }

        public async Task<TripViewDto?> GetViewByIdAsync(int id)
        {
            var entity = await _dbContext.ActiveTrip
                    .Include(q => q.Car)
                    .Include(q => q.TripLocations)
                    .ThenInclude(q => q.Location)
                    .Include(q => q.Driver)
                    .ThenInclude(q => q!.Info)
                    .Include(q => q.TripAmenities)
                    .ThenInclude(q => q.AmenityValue)
                    .ThenInclude(q => q.Amenity)
                    .Include(q => q.Reservations)
                    .ThenInclude(reservation => reservation.User)
                    .ThenInclude(user => user!.Info)
                    .FirstOrDefaultAsync(q => q.Id == id);

            if (entity == null)
            {
                return null;
            }

            return ActiveTripFactory.CreateView(entity);
        }

        public async Task<Trip> SaveAsync(Trip domainObject)
        {
            ActiveTripEntity? entity = null;

            if (domainObject.Id == 0)
            {
                // New Trip
                entity = new ActiveTripEntity
                {
                    Description = domainObject.Description,
                    DriverId = domainObject.DriverId,
                    CreationDate = domainObject.CreationDate,
                    DepartureDate = domainObject.DepartureDate,
                    CarId = domainObject.CarId,
                    Price = domainObject.Price,
                    Status = domainObject.Status,
                    TotalSeats = domainObject.TotalSeats,
                };

                // Add trip and related entities in a single transaction
                _dbContext.ActiveTrip.Add(entity);

                // Add amenities with navigation property
                var newAmenities = domainObject.TripAmenities
                    .Select(a => new ActiveTripAmenityEntity
                    {
                        Trip = entity, // Use navigation property instead of TripId
                        AmenityValueId = a.AmenityValueId,
                    })
                    .ToList();
                _dbContext.ActiveTripAmenity.AddRange(newAmenities);

                // Add locations with navigation property  
                var newLocations = domainObject.TripLocations
                    .Select(a => new ActiveTripLocationEntity
                    {
                        Trip = entity, // Use navigation property instead of TripId
                        LocationId = a.Id,
                        Priority = a.Priority,
                    })
                    .ToList();
                _dbContext.ActiveTripLocation.AddRange(newLocations);
            }
            else
            {
                // Existing Trip
                entity = await _dbContext.ActiveTrip
                    .Include(t => t.TripLocations)
                    .Include(t => t.TripAmenities)
                    .FirstOrDefaultAsync(t => t.Id == domainObject.Id && t.DriverId == domainObject.DriverId);

                if (entity == null)
                {
                    return null!;
                }

                // Update properties
                entity.Description = domainObject.Description;
                entity.DriverId = domainObject.DriverId;
                entity.CreationDate = domainObject.CreationDate;
                entity.DepartureDate = domainObject.DepartureDate;
                entity.CarId = domainObject.CarId;
                entity.Price = domainObject.Price;
                entity.Status = domainObject.Status;
                entity.TotalSeats = domainObject.TotalSeats;

                _dbContext.ActiveTrip.Attach(entity);
                _dbContext.Entry(entity).State = EntityState.Modified;

                // Update amenities and locations (similar logic as original TripRepository)
                // ... (amenity and location update logic)
            }

            await _dbContext.SaveChangesAsync();

            if (domainObject.Id == 0)
            {
                domainObject.UpdateIdAfterDbInsert(entity.Id);
            }

            return domainObject;
        }

        public async Task<PagedListDto<TripListItemDto>> SearchAsync(SearchTripsQuery tripFilter)
        {
            IQueryable<ActiveTripEntity> queryable = _dbContext.ActiveTrip
                .AsNoTracking()
                .Include(q => q.Car)
                .Include(q => q.TripLocations)
                .ThenInclude(q => q.Location)
                .Include(q => q.Driver)
                .ThenInclude(q => q!.Info)
                .Include(q => q.TripAmenities)
                .ThenInclude(q => q.AmenityValue)
                .ThenInclude(q => q.Amenity)
                .Where(q =>
                    (tripFilter.Id == null || tripFilter.Id == q.Id)
                    && (tripFilter.DriverId == null || tripFilter.DriverId.Value == q.DriverId)
                );

            // Filtering by location
            if(tripFilter.DestinationLocationId != null && tripFilter.DepartureLocationId != null)
            {
                queryable = queryable.Where(q =>
                    q.TripLocations.Any(t1 => t1.LocationId == tripFilter.DestinationLocationId) &&
                    q.TripLocations.Any(t2 => t2.LocationId == tripFilter.DepartureLocationId) &&
                    q.TripLocations.Where(t1 => t1.LocationId == tripFilter.DestinationLocationId)
                                   .Any(t1 => q.TripLocations
                                        .Where(t2 => t2.LocationId == tripFilter.DepartureLocationId)
                                        .Any(t2 => t1.Priority > t2.Priority)
                                   )
                );
            }

            var totalCount = await queryable.CountAsync();
            var results = await queryable.OrderBy(q => q.DepartureDate).Skip((tripFilter.CurrentPage - 1) * tripFilter.PageSize).Take(tripFilter.PageSize)
                .Select(entity => ActiveTripFactory.CreateListItem(entity))
                .ToListAsync();

            return new PagedListDto<TripListItemDto>
            {
                CurrentPage = tripFilter.CurrentPage,
                PageSize = results.Count,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)tripFilter.PageSize),
                Data = results
            };
        }

        public async Task<List<Amenity>> GetAmenities()
        {
            return await _dbContext.Amenity.Include(q => q.Values).Select(q => new Amenity()
            {
                Id = (Amenities)q.Id,
                IsBoolean = q.IsBoolean,
                Name = q.Name,
                Values = q.Values.Select(z => new AmenityValue()
                {
                    Id = z.Id,
                    Name = z.Name,
                    Value = z.Value
                }).ToList()
            }).ToListAsync();
        }

        public async Task DeleteAsync(int id, int userId)
        {
            await _dbContext.ActiveTrip.Where(q => q.Id == id && q.DriverId == userId).ExecuteDeleteAsync();
        }

        public async Task<List<UserTripDto>> GetUserUpcomingTripsAsync(int userId)
        {
            var twoHoursAgo = DateTime.UtcNow.AddHours(-2);
            
            // Get trips where user is driver
            var driverTrips = await _dbContext.ActiveTrip
                .AsNoTracking()
                .Include(t => t.TripLocations)
                .ThenInclude(tl => tl.Location)
                .Include(t => t.Driver)
                .ThenInclude(d => d!.Info)
                .Where(t => t.DriverId == userId && t.DepartureDate > twoHoursAgo)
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

            // Get trips where user is passenger (has approved reservation)
            var passengerTrips = await _dbContext.ActiveTripReservation
                .AsNoTracking()
                .Include(r => r.Trip)
                .ThenInclude(t => t.TripLocations)
                .ThenInclude(tl => tl.Location)
                .Include(r => r.Trip)
                .ThenInclude(t => t.Driver)
                .ThenInclude(d => d!.Info)
                .Where(r => r.UserId == userId 
                       && r.Status == ReservationStatus.Approved 
                       && r.Trip.DepartureDate > twoHoursAgo)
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

            // Combine and sort by departure date
            return driverTrips
                .Concat(passengerTrips)
                .OrderBy(t => t.DepartureDate)
                .ToList();
        }

        public async Task<MyUpcomingTripsDto> GetMyUpcomingTripsAsync(int userId)
        {
            var twoHoursAgo = DateTime.UtcNow.AddHours(-2);
            
            // Get trips where user is driver (top 5, most upcoming)
            var driverTrips = await _dbContext.ActiveTrip
                .AsNoTracking()
                .Include(t => t.TripLocations)
                .ThenInclude(tl => tl.Location)
                .Include(t => t.Driver)
                .ThenInclude(d => d!.Info)
                .Include(t => t.Car)
                .Include(t => t.TripAmenities)
                .ThenInclude(ta => ta.AmenityValue)
                .ThenInclude(av => av.Amenity)
                .Where(t => t.DriverId == userId && t.DepartureDate > twoHoursAgo)
                .OrderBy(t => t.DepartureDate)
                .Take(5)
                .Select(t => new MyTripDto
                {
                    Preview = new TripListItemDto
                    {
                        Id = t.Id,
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
                        Car = new TripCarDto
                        {
                            Id = t.Car.Id,
                            LicenseNumber = t.Car.LicenseNumber,
                            Maker = t.Car.Maker,
                            Model = t.Car.Model,
                            Year = t.Car.Year,
                            Color = t.Car.Color
                        },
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
                        Amenities = t.TripAmenities.Select(ta => new AmenityDto
                        {
                            Id = ta.AmenityValue.AmenityId,
                            Name = ta.AmenityValue.Amenity.Name,
                            Value = ta.AmenityValue.Value,
                            IsBoolean = ta.AmenityValue.Amenity.IsBoolean,
                            ValueName = ta.AmenityValue.Name,
                            AmenityValueId = ta.AmenityValueId
                        }).ToList()
                    },
                    ReservationId = null
                })
                .ToListAsync();

            // Get trips where user is passenger (has approved reservation, top 5, most upcoming)
            var passengerTrips = await _dbContext.ActiveTripReservation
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
                .ThenInclude(ta => ta.AmenityValue)
                .ThenInclude(av => av.Amenity)
                .Where(r => r.UserId == userId 
                       && r.Status == ReservationStatus.Approved 
                       && r.Trip.DepartureDate > twoHoursAgo)
                .OrderBy(r => r.Trip.DepartureDate)
                .Take(5)
                .Select(r => new MyTripDto
                {
                    Preview = new TripListItemDto
                    {
                        Id = r.Trip.Id,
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
                        Car = new TripCarDto
                        {
                            Id = r.Trip.Car.Id,
                            LicenseNumber = r.Trip.Car.LicenseNumber,
                            Maker = r.Trip.Car.Maker,
                            Model = r.Trip.Car.Model,
                            Year = r.Trip.Car.Year,
                            Color = r.Trip.Car.Color
                        },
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
                        Amenities = r.Trip.TripAmenities.Select(ta => new AmenityDto
                        {
                            Id = ta.AmenityValue.AmenityId,
                            Name = ta.AmenityValue.Amenity.Name,
                            Value = ta.AmenityValue.Value,
                            IsBoolean = ta.AmenityValue.Amenity.IsBoolean,
                            ValueName = ta.AmenityValue.Name,
                            AmenityValueId = ta.AmenityValueId
                        }).ToList()
                    },
                    ReservationId = r.Id
                })
                .ToListAsync();

            return new MyUpcomingTripsDto
            {
                AsDriver = driverTrips,
                AsPassenger = passengerTrips
            };
        }
    }
}