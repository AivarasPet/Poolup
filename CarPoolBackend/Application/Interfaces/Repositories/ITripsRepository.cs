using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface ITripsRepository
    {
        public Task<Trip> SaveAsync(Trip domainObject);
        public Task<IEnumerable<Trip>> SearchAsync(TripSearchPredicate predicate);
        public Task<Trip> GetByIdAsync(int id);
    }
}
