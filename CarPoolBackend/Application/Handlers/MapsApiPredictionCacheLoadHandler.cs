using Carpool.Application.Interfaces;
using Carpool.Application.Objects;
using Carpool.Infrastructure.Services;

namespace Carpool.Application.Handlers
{
    public class MapsApiPredictionCacheLoadHandler
    {
        private readonly ILocationPredictionRepository _locationPredictionRepository;
        private readonly IMapsApiResponseCacheService _mapsApiResponseCacheService;
        private const int _daysTillLocationPredictionExpires = 30;
        private const int _daysTillLocationPredictionExpiresInCache = 1;

        public MapsApiPredictionCacheLoadHandler(ILocationPredictionRepository locationPredictionRepository, IMapsApiResponseCacheService mapsApiResponseCacheService)
        {
            _locationPredictionRepository = locationPredictionRepository;
            _mapsApiResponseCacheService = mapsApiResponseCacheService;
        }

        public async Task ExecuteAsync()
        {
            await _locationPredictionRepository.DeleteOldLocationPredictions(DateTime.UtcNow.AddDays(-_daysTillLocationPredictionExpires));
            var locationPredictions = await _locationPredictionRepository.GetAll();
            TimeSpan expiration = TimeSpan.FromDays(_daysTillLocationPredictionExpiresInCache);

            foreach (var prediction in locationPredictions)
            {
                var cacheKey = LocationPredictionPredictionSettings.LocationPredictionsCachePrefix + prediction.Key;
                _mapsApiResponseCacheService.SetResponse(cacheKey, prediction.Prediction, expiration);
            }
        }
    }
}
