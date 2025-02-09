using Carpool.Domain.DomainObjects;
using Carpool.Domain.Filters;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface ITripRepository
    {
        public Task<Trip> SaveAsync(Trip domainObject);
        public Task<IEnumerable<Trip>> SearchAsync(TripFilter predicate);
        public Task<Trip> GetByIdAsync(int id);
    }
}
