using Carpool.Domain.Dto;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface ILocationRepository
    {
        public Task<List<LocationDto>> GetList();
    }
}
