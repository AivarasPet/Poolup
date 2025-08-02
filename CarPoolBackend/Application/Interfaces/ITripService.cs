using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Dto.Trips;
using Carpool.Application.Queries;

namespace Carpool.Application.Interfaces
{
    public interface ITripService
    {
        Task<PagedListDto<TripListItemDto>> SearchAsync(SearchTripsQuery predicate);
        Task<ServiceResult<Trip>> SaveAsync(Trip domainObject);
        Task<Trip?> GetByIdAsync(int id);
        Task<TripViewDto?> GetViewByIdAsync(int id);
        Task DeleteAsync(int id, int userId);
        Task<List<UserTripDto>> GetUserUpcomingTripsAsync(int userId);
        Task<MyUpcomingTripsDto> GetMyUpcomingTripsAsync(int userId);
    }
}
