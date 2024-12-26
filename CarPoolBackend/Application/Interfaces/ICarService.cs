using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;

namespace Carpool.Application.Interfaces
{
    public interface ICarService
    {
        public Task<IEnumerable<Car>> SearchAsync(CarFilter predicate);
        public Task<Car> SaveAsync(Car domainObject);
    }
}
