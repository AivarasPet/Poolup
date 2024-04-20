using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;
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
                UserId = domainObject.UserId,
                CreationDate = domainObject.CreationDate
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
                    && (predicate.UserId == null || predicate.UserId.Value == q.UserId)
                );

            var results = await queryable
                    .Select(entity => new Trip(entity.Id, entity.CreationDate, entity.Description, entity.UserId))
                    .ToListAsync();

            return results;
        }

        public Task DeleteAsync(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
