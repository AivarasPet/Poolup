using Carpool.Application.DTOs;
using Carpool.Application.DTOs.Trips;
using Carpool.Application.Queries;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface IArchivedTripRepository
    {
        Task<List<UserTripServiceDto>> GetUserArchivedTripsAsync(int userId);
        Task<PagedListDto<UserTripServiceDto>> GetUserArchivedTripsPagedAsync(GetArchivedTripsQuery query);
        Task<TripViewDto?> GetViewByIdAsync(int id, int currentUserId);
    }
}