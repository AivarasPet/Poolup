using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;

namespace Carpool.Application.Interfaces
{
    public interface ITripService
    {
        Task<IEnumerable<Trip>> SearchAsync(TripSearchPredicate predicate);
        Task<Trip> SaveAsync(Trip domainObject);
    }
}
