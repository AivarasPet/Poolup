using Carpool.Domain.Dto;

namespace Carpool.Application.Interfaces.Services
{
    public interface ILocationService
    {
        Task<List<LocationDto>> GetList();
    }
}
