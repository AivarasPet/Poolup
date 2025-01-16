using Carpool.Application.Interfaces;
using Carpool.Domain.DomainObjects;
using Carpool.Infrastructure.Options;
using Carpool.Infrastructure.Services;
using System.Timers;
using Timer = System.Timers.Timer;

namespace CarPool.Api.HostedServices
{
    public class CacheLoader : IHostedService
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private Timer _timer;
        private ILogger<CacheLoader> _logger;
        private const int _updateIntervalInMinutes = 20;
        private const int _daysTillLocationPredictionExpires = 30;
        private const int _daysTillLocationPredictionExpiresInCache = 1;

        public CacheLoader(IServiceScopeFactory serviceScopeFactory, ILogger<CacheLoader> logger)
        {
            _serviceScopeFactory = serviceScopeFactory;
            _logger = logger;
            _timer = new Timer();
        }

        public async void OnTimerElapsed(object? sender, ElapsedEventArgs e)
        {
            try
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var locationPredictionRepo = scope.ServiceProvider.GetRequiredService<ILocationPredictionRepository>();
                var googleMapsResponseCacheService = scope.ServiceProvider.GetRequiredService<GoogleMapsResponseCacheService>();
                await locationPredictionRepo.DeleteOldLocationPredictions(DateTime.UtcNow.AddDays(-_daysTillLocationPredictionExpires));
                var locationPredictions = await locationPredictionRepo.GetAll();
                SetPredictationsInCache(googleMapsResponseCacheService, locationPredictions, TimeSpan.FromDays(_daysTillLocationPredictionExpiresInCache));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating cache");
            }
            finally
            {
                _timer.Interval = TimeSpan.FromMinutes(_updateIntervalInMinutes).TotalMilliseconds;
                _timer.Start();
            }
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("CacheLoader service started.");

            _timer.Elapsed += OnTimerElapsed;
            _timer.AutoReset = false;
            _timer.Enabled = true;

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("CacheLoader service stopped.");

            _timer.Stop();
            _timer.Dispose();

            return Task.CompletedTask;
        }

        private void SetPredictationsInCache(GoogleMapsResponseCacheService cacheService, IEnumerable<LocationPrediction> predictions, TimeSpan expiration)
        {
            foreach (var prediction in predictions)
            {
                var cacheKey = GoogleMapsOptions.LocationPredictionsCacheKey + prediction.Key;
                cacheService.SetResponse(cacheKey, prediction.Prediction, expiration);
            }
        }
    }
}
