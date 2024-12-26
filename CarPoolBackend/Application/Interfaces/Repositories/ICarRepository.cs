using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface ICarRepository
    {
        public Task<ServiceResult<Car>>SaveAsync(Car domainObject);
        public Task<IEnumerable<Car>> SearchAsync(CarFilter predicate);
        public Task<Car>GetByIdAsync(int id);
    }
}
