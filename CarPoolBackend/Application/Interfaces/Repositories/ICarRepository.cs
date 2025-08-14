using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Application.Queries;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface ICarRepository
    {
        public Task<IEnumerable<Car>> SearchAsync(GetCarsQuery predicate);
        
        public Task<Car?> GetByIdAsync(int id, int userId);

        public Task<Car> SaveAsync(Car domainObject);

        public Task<Car?> UpdateAsync(int id, int userId, Car domainObject);

        public Task<bool> DeleteAsync(int id);

        public Task<int> GetCountAsync(int userId);
    }
}
