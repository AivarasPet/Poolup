using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Filters;

namespace Carpool.Application.Interfaces
{
    public interface ITripService
    {
        public Task<PagedListDto<Trip>> SearchAsync(TripFilter predicate);
        public Task<ServiceResult<Trip>> SaveAsync(Trip domainObject);
        public Task<Trip?> GetByIdAsync(int id);
    }
}
