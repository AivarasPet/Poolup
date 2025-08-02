using Carpool.Application.DTOs;
using Carpool.Application.Queries;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface IArchivedTripRepository
    {
        Task<List<UserTripServiceDto>> GetUserArchivedTripsAsync(int userId);
        Task<PagedResult<UserTripServiceDto>> GetUserArchivedTripsPagedAsync(GetArchivedTripsQuery query);
    }
}