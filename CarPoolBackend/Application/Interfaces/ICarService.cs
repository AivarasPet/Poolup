using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;

namespace Carpool.Application.Interfaces
{
    public interface ICarService
    {
        public Task<IEnumerable<Car>> SearchAsync(CarFilter predicate);
        
        public Task<ServiceResult<Car>> SaveAsync(Car domainObject);

        public Task<Car?> GetByIdAsync(int id, int userId);

        public Task<bool> DeleteAsync(int id);

        public Task<int> GetCountAsync(int userId);
    }
}
