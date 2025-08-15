using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Application.DTOs;
using Carpool.Application.DTOs.Trips;
using Carpool.Application.Queries;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface ITripRepository
    {
        Task<Trip> SaveAsync(Trip domainObject);
        Task<PagedListDto<TripListItemDto>> SearchAsync(SearchTripsQuery predicate);
        Task<Trip?> GetByIdAsync(int id);
        Task<TripViewDto?> GetViewByIdAsync(int id);
        Task<List<AmenityDto>> GetAmenities();
        Task DeleteAsync(int id, int userId);
    }
}
