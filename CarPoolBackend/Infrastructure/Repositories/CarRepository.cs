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
    public class CarRepository(CarPoolDbContext dbContext) : ICarRepository
    {
        private readonly CarPoolDbContext _dbContext = dbContext;

        public async Task<int> GetCountAsync(int userId)
        {
            return await _dbContext.Car.Where((car) => car.UserId == userId).CountAsync();
        }

        public async Task<Car?> GetByIdAsync(int id, int userId)
        {
            var entity = await _dbContext.Car.FirstOrDefaultAsync(
                (car) => car.Id == id && car.UserId == userId
            );

            if (entity == null)
            {
                return null;
            }

            return CarFactory.Create(entity);
        }

        public async Task<ServiceResult<Car>>SaveAsync(Car domainObject)
        {
            CarEntity entity = new()
            {
                Id = domainObject.Id,
                LicenseNumber = domainObject.LicenseNumber,
                Maker = domainObject.Maker,
                Model = domainObject.Model,
                Year = domainObject.Year,
                UserId = domainObject.UserId,
            };

            _dbContext.Car.Add(entity);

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

        public async Task<bool> DeleteAsync(int id)
        {
            var affectedEntities = await _dbContext
                .Car.Where((c) => c.Id == id)
                .ExecuteUpdateAsync((car) => car.SetProperty((entity) => entity.IsDeleted, true));

            return affectedEntities > 0;
        }
    }
}
