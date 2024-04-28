using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;
using Carpool.Infrastructure.Factories;
using Infrastructure.BaseDbContexts;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class TripRepository : ITripsRepository
    {

        private readonly CarPoolDbContext _dbContext;

        public TripRepository(CarPoolDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Trip> GetByIdAsync(int id)
        {
            IEnumerable<Trip> inquiries = await SearchAsync(new TripSearchPredicate() { Id = id });
            return inquiries.First();
        }


        public async Task<Trip> SaveAsync(Trip domainObject)
        {
            TripEntity entity = new TripEntity
            {
                Id = domainObject.Id,
                Description = domainObject.Description,
                DriverId = domainObject.DriverId,
                CreationDate = domainObject.CreationDate,
                DepartureDate = domainObject.DepartureDate,
                BaggageAllowed = domainObject.BaggageAllowed,
                DestinationCity = domainObject.DestinationCity,
                DestinationAddress = domainObject.DestinationAddress,
                DestinationLatitude = domainObject.DestinationLatitude,
                DestinationLongitude = domainObject.DestinationLongitude,
                CarId = domainObject.CarId,
                ConversationsAllowed = domainObject.ConversationsAllowed,
                GenderAmenity = domainObject.GenderAmenity,
                IsMusicPlayed = domainObject.IsMusicPlayed,
                OriginAddress = domainObject.OriginAddress,
                OriginCity = domainObject.OriginCity,
                OriginLatitude = domainObject.OriginLatitude,
                OriginLongitude = domainObject.OriginLongitude,
                PetsAllowed = domainObject.PetsAllowed,
                PickupRadiusInMeters = domainObject.PickupRadiusInMeters,
                Price = domainObject.Price,
                SmokingAllowed = domainObject.SmokingAllowed,
                Status = domainObject.Status,
                TakenSeats = domainObject.TakenSeats,
                TotalSeats = domainObject.TotalSeats,
            };

            if (domainObject.IsNew)
            {
                _dbContext.Trip.Add(entity);
            }
            else
            {
                _dbContext.Trip.Attach(entity);
                _dbContext.Entry(entity).State = EntityState.Modified;
            }

            await _dbContext.SaveChangesAsync();

            domainObject.UpdateIdAfterDbInsert(entity.Id);
            return domainObject;
        }

        public async Task<IEnumerable<Trip>> SearchAsync(TripSearchPredicate predicate)
        {
            IQueryable<TripEntity> queryable = _dbContext
                .Trip
                .Where(q => (predicate.Id == null || predicate.Id == q.Id)
                    && (predicate.DriverId == null || predicate.DriverId.Value == q.DriverId)
                );

            var results = await queryable
                    .Select(entity => TripFactory.Create(entity))
                    .ToListAsync();

            return results;
        }

        public Task DeleteAsync(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
