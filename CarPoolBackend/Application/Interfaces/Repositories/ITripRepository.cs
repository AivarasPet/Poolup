using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Filters;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface ITripRepository
    {
        public Task<Trip> SaveAsync(Trip domainObject);
        public Task<PagedListDto<Trip>> SearchAsync(TripFilter predicate);
        public Task<Trip?> GetByIdAsync(int id);
        public Task<List<Amenity>> GetAmenities();
    }
}
