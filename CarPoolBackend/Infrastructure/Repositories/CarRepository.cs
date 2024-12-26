using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;
using Carpool.Infrastructure.Entities;
using Carpool.Infrastructure.Factories;
using Infrastructure.BaseDbContexts;
using Microsoft.EntityFrameworkCore;

namespace Carpool.Infrastructure.Repositories
{
    public class CarRepository : ICarRepository
    {
        private readonly CarPoolDbContext _dbContext;

        public CarRepository(CarPoolDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Car>GetByIdAsync(int id)
        {
            var entity = await _dbContext.Car.FindAsync(id);

            if (entity == null)
            {
                throw new KeyNotFoundException($"No entity found with ID {id}");
            }

            return CarFactory.Create(entity);
        }

        public async Task<ServiceResult<Car>>SaveAsync(Car domainObject)
        {
            CarEntity entity = new CarEntity
            {
                Id = domainObject.Id,
                Maker = domainObject.Maker,
                Model = domainObject.Model,
                Year = domainObject.Year,
                UserId = domainObject.UserId,
            };

            if (domainObject.IsNew)
            {
                _dbContext.Car.Add(entity);
            }
            else
            {
                _dbContext.Car.Attach(entity);
                _dbContext.Entry(entity).State = EntityState.Modified;
            }

            await _dbContext.SaveChangesAsync();

            domainObject.UpdateIdAfterDbInsert(entity.Id);
            return new ServiceResult<Car>()
            {
                Result = domainObject
            };
        }

        public async Task<IEnumerable<Car>> SearchAsync(CarFilter predicate)
        {
            IQueryable<CarEntity> queryable = _dbContext.Car.Where(q =>
                (predicate.Id == null || predicate.Id == q.Id)
                && (predicate.UserId == null || predicate.UserId.Value == q.UserId)
            );

            var results = await queryable.Select(entity => CarFactory.Create(entity)).ToListAsync();

            return results;
        }
    }
}
