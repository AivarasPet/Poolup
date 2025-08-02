using Carpool.Application.DTOs;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface ILocationRepository
    {
        public Task<List<LocationServiceDto>> GetList();
    }
}
