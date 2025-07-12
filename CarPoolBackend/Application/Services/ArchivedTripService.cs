using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.Dto.Trips;

namespace Carpool.Application.Services
{
    public class ArchivedTripService : IArchivedTripService
    {
        private readonly IArchivedTripRepository _archivedTripRepository;

        public ArchivedTripService(IArchivedTripRepository archivedTripRepository)
        {
            _archivedTripRepository = archivedTripRepository;
        }

        public async Task<List<UserTripDto>> GetUserArchivedTripsAsync(int userId)
        {
            return await _archivedTripRepository.GetUserArchivedTripsAsync(userId);
        }
    }
}