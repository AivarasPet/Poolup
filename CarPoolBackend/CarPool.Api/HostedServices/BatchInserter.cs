using Carpool.Application.Interfaces.Handlers;
using System.Timers;
using Timer = System.Timers.Timer;

namespace CarPool.Api.HostedServices
{
    public class BatchInserter : IHostedService
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private Timer _timer;
        private ILogger<CacheLoader> _logger;
        private const int _updateIntervalInSeconds = 20;
  

        public BatchInserter(IServiceScopeFactory serviceScopeFactory, ILogger<CacheLoader> logger)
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
                var locationPredictionInsertHandler = scope.ServiceProvider.GetRequiredService<ILocationPredictionInsertHandler>();
                await locationPredictionInsertHandler.ExecuteAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating cache");
            }
            finally
            {
                _timer.Interval = TimeSpan.FromSeconds(_updateIntervalInSeconds).TotalMilliseconds;
                _timer.Start();
            }
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("BatchInserter service started.");

            _timer.Elapsed += OnTimerElapsed;
            _timer.AutoReset = false;
            _timer.Enabled = true;

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("BatchInserter service stopped.");

            _timer.Stop();
            _timer.Dispose();

            return Task.CompletedTask;
        }
    }
}
