using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Handlers;
using Carpool.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Carpool.Application.Handlers
{
    public class LocationPredictionInsertHandler : ILocationPredictionInsertHandler
    {
        private readonly LocationPredictionQueue _locationPredictionQueue;
        private readonly IServiceScopeFactory _serviceScopeFactory;

        public LocationPredictionInsertHandler(LocationPredictionQueue locationPredictionQueue, IServiceScopeFactory serviceScopeFactory)
        {
            _locationPredictionQueue = locationPredictionQueue;
            _serviceScopeFactory = serviceScopeFactory;
        }

        public async Task ExecuteAsync()
        {
            using var scope = _serviceScopeFactory.CreateScope();
            if(!_locationPredictionQueue.IsEmpty())
            {
                var locationPredictionRepository = scope.ServiceProvider.GetRequiredService<ILocationPredictionRepository>();
                var predictions = _locationPredictionQueue.DequeueBatch(100);
                await locationPredictionRepository.UpdateOrInsertLocationPredictions(predictions);
            }
        }
    }
}
