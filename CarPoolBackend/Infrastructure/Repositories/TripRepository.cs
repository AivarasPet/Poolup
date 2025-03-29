using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.DomainObjects;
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

        public async Task<Trip> GetByIdAsync(int id)
        {
            IEnumerable<Trip> inquiries = await SearchAsync(new TripFilter() { Id = id });
            return inquiries.First();
        }

        public async Task<Trip> SaveAsync(Trip domainObject)
        {
            // Retrieve the existing Trip and related entities (only for existing trips)
            TripEntity entity = null;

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
                    TakenSeats = domainObject.TakenSeats,
                    TotalSeats = domainObject.TotalSeats,
                };

                // Add the new trip to the database
                _dbContext.Trip.Add(entity);
                await _dbContext.SaveChangesAsync();

                // Add new related entities for a new trip
                var newAmenities = domainObject.TripAmenities
                    .Select(a => new TripAmenityEntity
                    {
                        TripId = entity.Id, // Set TripId after entity is saved
                        AmenityValueId = a.AmenityValueId
                    })
                    .ToList();
                _dbContext.TripAmenity.AddRange(newAmenities);

                var newLocations = domainObject.TripLocations
                    .Select(a => new TripLocationEntity
                    {
                        TripId = entity.Id, // Set TripId after entity is saved
                        LocationId = a.Id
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
                    return null;
                }

                // Update properties
                entity.Description = domainObject.Description;
                entity.DriverId = domainObject.DriverId;
                entity.CreationDate = domainObject.CreationDate;
                entity.DepartureDate = domainObject.DepartureDate;
                entity.CarId = domainObject.CarId;
                entity.Price = domainObject.Price;
                entity.Status = domainObject.Status;
                entity.TakenSeats = domainObject.TakenSeats;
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
            if (domainObject.Id == 0 || domainObject.Id == null)
            {
                // Set the domainObject Id after insertion for the new trip
                domainObject.UpdateIdAfterDbInsert(entity.Id);
            }

            return domainObject;
        }

        public async Task<IEnumerable<Trip>> SearchAsync(TripFilter predicate)
        {
            IQueryable<TripEntity> queryable = _dbContext.Trip
                .Include(q => q.TripLocations)
                .Include(q => q.Driver)
                .Include(q => q.TripAmenities)
                .ThenInclude(q => q.AmenityValue)
                .ThenInclude(q => q.Amenity)
                .Where(q =>
                    (predicate.Id == null || predicate.Id == q.Id)
                    && (predicate.DriverId == null || predicate.DriverId.Value == q.DriverId)
                );

            // Filtering by location
            if(predicate.DestinationLocationId != null && predicate.DepartureLocationId != null)
            {
                queryable = queryable.Where(q =>
                    q.TripLocations.Any(t1 => t1.LocationId == predicate.DestinationLocationId) &&
                    q.TripLocations.Any(t2 => t2.LocationId == predicate.DepartureLocationId) &&
                    q.TripLocations.Where(t1 => t1.LocationId == predicate.DestinationLocationId)
                                   .Any(t1 => q.TripLocations
                                               .Where(t2 => t2.LocationId == predicate.DepartureLocationId)
                                               .Any(t2 => t1.Priority > t2.Priority)
                                   )
                );
            }

            var results = await queryable
                .Select(entity => TripFactory.Create(entity))
                .ToListAsync();

            return results;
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
    }
}
