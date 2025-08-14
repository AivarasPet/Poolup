using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Application.Queries;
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
            return await _dbContext.Car.Where((car) => car.UserId == userId && !car.IsDeleted).CountAsync();
        }

        public async Task<Car?> GetByIdAsync(int id, int userId)
        {
            var entity = await _dbContext.Car.FirstOrDefaultAsync(
                (car) => car.Id == id && car.UserId == userId && !car.IsDeleted
            );

            if (entity == null)
            {
                return null;
            }

            return CarFactory.Create(entity);
        }

        public async Task<Car> SaveAsync(Car domainObject)
        {
            CarEntity entity = new()
            {
                Id = domainObject.Id,
                LicenseNumber = domainObject.LicenseNumber,
                Maker = domainObject.Maker,
                Model = domainObject.Model,
                Year = domainObject.Year,
                Color = domainObject.Color,
                UserId = domainObject.UserId,
            };

            _dbContext.Car.Add(entity);

            await _dbContext.SaveChangesAsync();

            domainObject.UpdateIdAfterDbInsert(entity.Id);
            return domainObject;
        }

        public async Task<Car?> UpdateAsync(int id, int userId, Car domainObject)
        {
            var existingEntity = await _dbContext.Car.FirstOrDefaultAsync(
                c => c.Id == id && c.UserId == userId && !c.IsDeleted
            );

            if (existingEntity == null)
            {
                return null;
            }

            // Only update the color field for now, preserving historical data integrity
            existingEntity.Color = domainObject.Color;

            await _dbContext.SaveChangesAsync();

            return CarFactory.Create(existingEntity);
        }

        public async Task<IEnumerable<Car>> SearchAsync(GetCarsQuery predicate)
        {
            var queryable = _dbContext.Car.Where(q => predicate.UserId == q.UserId && !q.IsDeleted);

            return await queryable.Select(entity => CarFactory.Create(entity)).ToListAsync();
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
