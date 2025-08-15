using Carpool.Domain.Enum;

namespace Carpool.Application.Interfaces.Services
{
    public interface IWebCache
    {
        public List<Amenities> Amenities { get; }
        public Task Reset();
    }
}
