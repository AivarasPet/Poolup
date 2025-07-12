using Carpool.Domain.Dto.Trips;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface IArchivedTripRepository
    {
        Task<List<UserTripDto>> GetUserArchivedTripsAsync(int userId);
    }
}