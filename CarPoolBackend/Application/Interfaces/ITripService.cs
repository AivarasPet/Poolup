using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;

namespace Carpool.Application.Interfaces
{
    public interface ITripService
    {
        public Task<IEnumerable<Trip>> SearchAsync(TripSearchPredicate predicate);
        public Task<Trip> SaveAsync(Trip domainObject);
        public Task<Trip> GetByIdAsync(int id);
    }
}
