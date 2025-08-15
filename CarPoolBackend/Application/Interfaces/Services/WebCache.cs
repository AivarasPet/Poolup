using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.DTOs.Trips;
using Microsoft.Extensions.DependencyInjection;

namespace Carpool.Application.Interfaces.Services
{
    public class WebCache : IWebCache
    {
        private readonly IServiceProvider _serviceProvider;

        public WebCache(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public List<AmenityDto> Amenities { private set; get; } = new();

        public async Task Reset()
        {
            using var scope = _serviceProvider.CreateScope();
            var tripRepository = scope.ServiceProvider.GetRequiredService<IActiveTripRepository>();
            Amenities = await tripRepository.GetAmenities();
        }
    }
}
