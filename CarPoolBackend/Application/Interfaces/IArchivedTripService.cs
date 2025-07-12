using Carpool.Domain.Dto.Trips;

namespace Carpool.Application.Interfaces
{
    public interface IArchivedTripService
    {
        Task<List<UserTripDto>> GetUserArchivedTripsAsync(int userId);
    }
}