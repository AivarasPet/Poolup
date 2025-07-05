using CarPool.Api.HostedServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarPool.Api.Controllers
{
    [Route("api/health")]
    [ApiController]
    public class HealthController : ControllerBase
    {
        private readonly TripArchivalHostedService _tripArchivalService;
        private readonly ILogger<HealthController> _logger;

        public HealthController(
            TripArchivalHostedService tripArchivalService,
            ILogger<HealthController> logger)
        {
            _tripArchivalService = tripArchivalService;
            _logger = logger;
        }

        [HttpGet("trip-archival")]
        [AllowAnonymous]
        public IActionResult GetTripArchivalHealth()
        {
            try
            {
                var (isHealthy, status, lastSuccessfulRun, consecutiveFailures) = _tripArchivalService.GetHealthStatus();

                var response = new
                {
                    Service = "TripArchival",
                    IsHealthy = isHealthy,
                    Status = status,
                    LastSuccessfulRun = lastSuccessfulRun == DateTime.MinValue ? "Never" : lastSuccessfulRun.ToString("yyyy-MM-dd HH:mm:ss UTC"),
                    ConsecutiveFailures = consecutiveFailures,
                    Timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC")
                };

                return isHealthy ? Ok(response) : StatusCode(503, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving trip archival health status");
                return StatusCode(500, new { Service = "TripArchival", Status = "Error", Message = "Unable to retrieve health status" });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetOverallHealth()
        {
            try
            {
                var (isHealthy, status, lastSuccessfulRun, consecutiveFailures) = _tripArchivalService.GetHealthStatus();

                var response = new
                {
                    Status = isHealthy ? "Healthy" : "Unhealthy",
                    Services = new
                    {
                        TripArchival = new
                        {
                            IsHealthy = isHealthy,
                            Status = status,
                            LastSuccessfulRun = lastSuccessfulRun == DateTime.MinValue ? "Never" : lastSuccessfulRun.ToString("yyyy-MM-dd HH:mm:ss UTC"),
                            ConsecutiveFailures = consecutiveFailures
                        }
                    },
                    Timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC")
                };

                return isHealthy ? Ok(response) : StatusCode(503, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving overall health status");
                return StatusCode(500, new { Status = "Error", Message = "Unable to retrieve health status" });
            }
        }
    }
}