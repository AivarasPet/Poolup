using Carpool.Application.DTOs;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Interfaces.Services;

namespace Carpool.Application.Services
{
    public class LocationService : ILocationService
    {
        private readonly ILocationRepository _locationRepository;

        public LocationService(ILocationRepository locationRepository)
        {
            _locationRepository = locationRepository;
        }

        public async Task<List<LocationServiceDto>> GetList()
            => await _locationRepository.GetList();
    }
}
