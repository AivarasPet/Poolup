using Carpool.Application.DTOs.Trips;

namespace Carpool.Application.Interfaces.Services
{
    public interface IWebCache
    {
        public List<AmenityDto> Amenities { get; }
        public Task Reset();
    }
}
