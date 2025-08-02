using Carpool.Application.DTOs;

namespace Carpool.Application.Interfaces.Services
{
    public interface ILocationService
    {
        Task<List<LocationServiceDto>> GetList();
    }
}
