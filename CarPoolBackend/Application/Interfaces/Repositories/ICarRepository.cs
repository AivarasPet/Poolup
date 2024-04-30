using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface ICarRepository
    {
        public Task<Car> SaveAsync(Car domainObject);
        public Task<IEnumerable<Car>> SearchAsync(CarSearchPredicate predicate);
        public Task<Car> GetByIdAsync(int id);
    }
}
