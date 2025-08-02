using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Dto.Trips;
using Carpool.Application.Queries;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface ITripRepository
    {
        Task<Trip> SaveAsync(Trip domainObject);
        Task<PagedListDto<TripListItemDto>> SearchAsync(SearchTripsQuery predicate);
        Task<Trip?> GetByIdAsync(int id);
        Task<TripViewDto?> GetViewByIdAsync(int id);
        Task<List<Amenity>> GetAmenities();
        Task DeleteAsync(int id, int userId);
    }
}
