using CarPool.Api.HostedServices;
using CarPool.Api.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CarPool.IntegrationTests.Infrastructure;

public class MockTripArchivalHostedService : TripArchivalHostedService
{
    public MockTripArchivalHostedService(
        IServiceProvider serviceProvider,
        ILogger<TripArchivalHostedService> logger,
        IOptions<TripArchivalOptions> options) 
        : base(serviceProvider, logger, options)
    {
    }

    public new (bool IsHealthy, string Status, DateTime LastSuccessfulRun, int ConsecutiveFailures) GetHealthStatus()
    {
        return (true, "Healthy", DateTime.UtcNow, 0);
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Do nothing in tests - don't run the background service
        return Task.CompletedTask;
    }
}