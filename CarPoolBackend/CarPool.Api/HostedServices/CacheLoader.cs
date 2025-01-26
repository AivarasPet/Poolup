using Carpool.Application.Handlers;
using System.Timers;
using Timer = System.Timers.Timer;

namespace CarPool.Api.HostedServices
{
    public class CacheLoader : IHostedService
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private Timer _locationPredictionTimer;
        private Timer _conversationParticipantTimer;
        private ILogger<CacheLoader> _logger;
        private const int _predictionUpdateIntervalInMinutes = 20;
        private const int _conversationParticipantsUpdateIntervalInSeconds = 5;

        public CacheLoader(IServiceScopeFactory serviceScopeFactory, ILogger<CacheLoader> logger)
        {
            _serviceScopeFactory = serviceScopeFactory;
            _logger = logger;
            _locationPredictionTimer = new Timer();
            _conversationParticipantTimer = new Timer();
        }

        public async void OnLocationPredictionTimerElapsed(object? sender, ElapsedEventArgs e)
        {
            try
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var mapsApiPredictionCacheLoadHandler = scope.ServiceProvider.GetRequiredService<MapsApiPredictionCacheLoadHandler>();
                await mapsApiPredictionCacheLoadHandler.ExecuteAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating location prediction cache");
            }
            finally
            {
                _locationPredictionTimer.Interval = TimeSpan.FromMinutes(_predictionUpdateIntervalInMinutes).TotalMilliseconds;
                _locationPredictionTimer.Start();
            }
        }

        public async void OnConversationParticipantTimerElapsed(object? sender, ElapsedEventArgs e)
        {
            try
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var mapsApiPredictionCacheLoadHandler = scope.ServiceProvider.GetRequiredService<ConversationParticipantCacheLoadHandler>();
                await mapsApiPredictionCacheLoadHandler.ExecuteAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating conversation participant cache");
            }
            finally
            {
                _conversationParticipantTimer.Interval = TimeSpan.FromSeconds(_conversationParticipantsUpdateIntervalInSeconds).TotalMilliseconds;
                _conversationParticipantTimer.Start();
            }
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("CacheLoader service started.");

            _locationPredictionTimer.Elapsed += OnLocationPredictionTimerElapsed;
            _locationPredictionTimer.AutoReset = false;
            _locationPredictionTimer.Enabled = true;

            _conversationParticipantTimer.Elapsed += OnConversationParticipantTimerElapsed;
            _conversationParticipantTimer.AutoReset = false;
            _conversationParticipantTimer.Enabled = true;

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("CacheLoader service stopped.");

            _locationPredictionTimer.Stop();
            _locationPredictionTimer.Dispose();  
            
            _conversationParticipantTimer.Stop();
            _conversationParticipantTimer.Dispose();

            return Task.CompletedTask;
        }
    }
}
