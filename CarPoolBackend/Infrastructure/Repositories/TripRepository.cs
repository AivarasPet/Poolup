using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Dto.Trips;
using Carpool.Domain.Enum;
using Carpool.Domain.Filters;
using Carpool.Infrastructure.Entities;
using Carpool.Infrastructure.Factories;
using Infrastructure.BaseDbContexts;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class TripRepository : ITripRepository
    {
        private readonly CarPoolDbContext _dbContext;

        public TripRepository(CarPoolDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Trip?> GetByIdAsync(int id)
        {
            TripEntity? tripEntity = await _dbContext.Trip
                   .Include(q => q.TripLocations)
                   .ThenInclude(q => q.Location)
                   .Include(q => q.Driver)
                   .ThenInclude(q => q!.Info)
                   .Include(q => q.TripAmenities)
                   .ThenInclude(q => q.AmenityValue)
                   .ThenInclude(q => q.Amenity)
                   .FirstOrDefaultAsync(q => q.Id == id);

            if (tripEntity == null)
            {
                return null;
            }

            return TripFactory.Create(tripEntity);
        }

        public async Task<TripViewDto?> GetViewByIdAsync(int id)
        {
            var tripEntity = await _dbContext.Trip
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

            if (tripEntity == null)
            {
                return null;
            }

            return TripFactory.CreateView(tripEntity);
        }

        public async Task<Trip> SaveAsync(Trip domainObject)
        {
            // Retrieve the existing Trip and related entities (only for existing trips)
            TripEntity? entity = null;

            if (domainObject.Id == 0)
            {
                // New Trip, don't fetch from DB
                entity = new TripEntity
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

                // Add the new trip to the database
                _dbContext.Trip.Add(entity);
                await _dbContext.SaveChangesAsync();

                // Add new related entities for a new trip
                var newAmenities = domainObject.TripAmenities
                    .Select(a => new TripAmenityEntity
                    {
                        TripId = entity.Id,
                        AmenityValueId = a.AmenityValueId,
                    })
                    .ToList();
                _dbContext.TripAmenity.AddRange(newAmenities);

                var newLocations = domainObject.TripLocations
                    .Select(a => new TripLocationEntity
                    {
                        TripId = entity.Id, 
                        LocationId = a.Id,
                        Priority = a.Priority,
                    })
                    .ToList();
                _dbContext.TripLocation.AddRange(newLocations);
            }
            else
            {
                // Existing Trip, fetch from DB along with related TripLocations and TripAmenities
                entity = await _dbContext.Trip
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

                // Attach entity and mark as modified for update
                _dbContext.Trip.Attach(entity);
                _dbContext.Entry(entity).State = EntityState.Modified;

                #region Amenities
                // Update amenities (no DB reads inside loop)
                var tripAmenityIds = domainObject.TripAmenities.Select(a => a.AmenityId).ToList();

                // Remove old amenities not in the new list
                var amenitiesToRemove = entity.TripAmenities
                    .Where(q => !tripAmenityIds.Contains(q.AmenityValue.AmenityId))
                    .ToList();

                _dbContext.TripAmenity.RemoveRange(amenitiesToRemove);

                // Add new amenities
                var newAmenities = domainObject.TripAmenities
                    .Where(a => !entity.TripAmenities.Any(ta => ta.AmenityValue.AmenityId == a.AmenityId))
                    .Select(a => new TripAmenityEntity
                    {
                        TripId = entity.Id,
                        AmenityValueId = a.AmenityValueId
                    })
                    .ToList();

                // Insert new amenities
                _dbContext.TripAmenity.AddRange(newAmenities);
                #endregion

                #region TripLocations
                // Update trip locations (no DB reads inside loop)
                var tripLocationIds = domainObject.TripLocations.Select(a => a.Id).ToList();

                // Remove old locations not in the new list
                var locationsToRemove = entity.TripLocations
                    .Where(q => !tripLocationIds.Contains(q.LocationId))
                    .ToList();

                _dbContext.TripLocation.RemoveRange(locationsToRemove);

                // Add new locations
                var newLocations = domainObject.TripLocations
                    .Where(a => !entity.TripLocations.Any(ta => ta.LocationId == a.Id))
                    .Select(a => new TripLocationEntity
                    {
                        TripId = entity.Id,
                        LocationId = a.Id
                    })
                    .ToList();

                // Insert new locations
                _dbContext.TripLocation.AddRange(newLocations);
                #endregion
            }

            // Save changes to the database
            await _dbContext.SaveChangesAsync();

            // Update the Id after the database insert (in case of a new trip)
            if (domainObject.Id == 0)
            {
                // Set the domainObject Id after insertion for the new trip
                domainObject.UpdateIdAfterDbInsert(entity.Id);
            }

            return domainObject;
        }

        public async Task<PagedListDto<TripListItemDto>> SearchAsync(TripFilter tripFilter)
        {
            IQueryable<TripEntity> queryable = _dbContext.Trip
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
                .Select(entity => TripFactory.CreateListItem(entity))
                .ToListAsync();

            PagedListDto<TripListItemDto> toReturn = new()
            {
                CurrentPage = tripFilter.CurrentPage,
                PageSize = results.Count,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)tripFilter.PageSize),
                Data = results
            };

            return toReturn;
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
                    Name = z.Name,
                    Value = z.Value
                }).ToList()
            }).ToListAsync();
        }

        public async Task DeleteAsync(int id, int userId)
        {
            await _dbContext.Trip.Where(q => q.Id == id && q.DriverId == userId).ExecuteDeleteAsync();
        }
    }
}
