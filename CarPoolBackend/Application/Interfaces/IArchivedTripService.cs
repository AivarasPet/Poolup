using Carpool.Application.DTOs;
using Carpool.Application.Queries;

namespace Carpool.Application.Interfaces
{
    public interface IArchivedTripService
    {
        Task<List<UserTripServiceDto>> GetUserArchivedTripsAsync(int userId);
        Task<PagedListDto<UserTripServiceDto>> GetUserArchivedTripsPagedAsync(GetArchivedTripsQuery query);
    }
}