using Carpool.Application.Interfaces;
using Carpool.Application.Services;
using CarPool.Api.Options;
using Microsoft.Extensions.Options;
using System.Diagnostics;

namespace CarPool.Api.HostedServices
{
    public class TripArchivalHostedService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<TripArchivalHostedService> _logger;
        private readonly TripArchivalOptions _options;
        private DateTime _lastSuccessfulRun = DateTime.MinValue;
        private int _consecutiveFailures = 0;
        private const int MAX_CONSECUTIVE_FAILURES = 5;
        private const int ARCHIVAL_INTERVAL_SECONDS = 10;

        public TripArchivalHostedService(
            IServiceProvider serviceProvider,
            ILogger<TripArchivalHostedService> logger,
            IOptions<TripArchivalOptions> options)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _options = options.Value;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Trip Archival Hosted Service started with {IntervalSeconds} second interval, Grace Period: {GracePeriodHours} hours", 
                ARCHIVAL_INTERVAL_SECONDS, _options.GracePeriodHours);

            // Run immediately on startup if configured
            if (_options.RunOnStartup)
            {
                _logger.LogInformation("Running trip archival on startup");
                await PerformArchivalAsync(stoppingToken);
            }

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // Run every ARCHIVAL_INTERVAL_SECONDS
                    await Task.Delay(TimeSpan.FromSeconds(ARCHIVAL_INTERVAL_SECONDS), stoppingToken);
                    
                    if (!stoppingToken.IsCancellationRequested)
                    {
                        await PerformArchivalAsync(stoppingToken);
                    }
                }
                catch (OperationCanceledException)
                {
                    _logger.LogInformation("Trip Archival Hosted Service is stopping");
                    break;
                }
                catch (Exception ex)
                {
                    _consecutiveFailures++;
                    _logger.LogError(ex, "Error occurred while performing trip archival. Consecutive failures: {ConsecutiveFailures}", _consecutiveFailures);
                    
                    if (_consecutiveFailures >= MAX_CONSECUTIVE_FAILURES)
                    {
                        _logger.LogCritical("Maximum consecutive failures ({MaxFailures}) reached. Service will continue but requires attention.", MAX_CONSECUTIVE_FAILURES);
                        // Could implement circuit breaker pattern here
                    }
                }
            }

            _logger.LogInformation("Trip Archival Hosted Service stopped");
        }

        private async Task PerformArchivalAsync(CancellationToken cancellationToken)
        {
            var stopwatch = Stopwatch.StartNew();
            _logger.LogInformation("Starting trip archival process");

            // Create a new scope for dependency injection
            using var scope = _serviceProvider.CreateScope();
            var tripArchivalService = scope.ServiceProvider.GetRequiredService<ITripArchivalService>();

            try
            {
                await tripArchivalService.ArchiveEligibleTripsAsync();
                
                stopwatch.Stop();
                _lastSuccessfulRun = DateTime.UtcNow;
                _consecutiveFailures = 0; // Reset failure counter on success
                
                _logger.LogInformation("Trip archival process completed successfully in {ElapsedMs}ms", stopwatch.ElapsedMilliseconds);
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Trip archival process failed after {ElapsedMs}ms", stopwatch.ElapsedMilliseconds);
                throw; // Re-throw to be caught by the outer try-catch
            }
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Trip Archival Hosted Service is stopping gracefully");
            await base.StopAsync(cancellationToken);
            _logger.LogInformation("Trip Archival Hosted Service stopped gracefully. Last successful run: {LastSuccessfulRun}", _lastSuccessfulRun);
        }

        // Health check method that can be called by monitoring systems
        public (bool IsHealthy, string Status, DateTime LastSuccessfulRun, int ConsecutiveFailures) GetHealthStatus()
        {
            var timeSinceLastRun = DateTime.UtcNow - _lastSuccessfulRun;
            var isHealthy = _consecutiveFailures < MAX_CONSECUTIVE_FAILURES && 
                           (_lastSuccessfulRun == DateTime.MinValue || timeSinceLastRun < TimeSpan.FromSeconds(ARCHIVAL_INTERVAL_SECONDS * 2));
            
            var status = isHealthy ? "Healthy" : 
                        _consecutiveFailures >= MAX_CONSECUTIVE_FAILURES ? "Critical" : "Warning";
            
            return (isHealthy, status, _lastSuccessfulRun, _consecutiveFailures);
        }
    }
}