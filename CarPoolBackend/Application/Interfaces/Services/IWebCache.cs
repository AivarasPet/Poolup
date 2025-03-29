using Carpool.Domain.DomainObjects;

namespace Carpool.Application.Interfaces.Services
{
    public interface IWebCache
    {
        public List<Amenity> Amenities { get; }
        public Task Reset();
    }
}
