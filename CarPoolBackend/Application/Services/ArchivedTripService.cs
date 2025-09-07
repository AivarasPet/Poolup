using Carpool.Application.DTOs;
using Carpool.Application.DTOs.Trips;
using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Queries;

namespace Carpool.Application.Services
{
    public class ArchivedTripService : IArchivedTripService
    {
        private readonly IArchivedTripRepository _archivedTripRepository;

        public ArchivedTripService(IArchivedTripRepository archivedTripRepository)
        {
            _archivedTripRepository = archivedTripRepository;
        }

        public async Task<List<UserTripServiceDto>> GetUserArchivedTripsAsync(int userId)
        {
            return await _archivedTripRepository.GetUserArchivedTripsAsync(userId);
        }

        public async Task<PagedListDto<UserTripServiceDto>> GetUserArchivedTripsPagedAsync(GetArchivedTripsQuery query)
        {
            return await _archivedTripRepository.GetUserArchivedTripsPagedAsync(query);
        }

        public async Task<TripViewDto?> GetViewByIdAsync(int id, int currentUserId)
        {
            return await _archivedTripRepository.GetViewByIdAsync(id, currentUserId);
        }
    }
}