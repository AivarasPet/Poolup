using CarPool.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace CarPool.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VersionController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public VersionController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("minSupportedVersion")]
        public ActionResult<VersionDto> GetMinSupportedVersion([FromQuery] string? currentVersion = null)
        {
            var minSupportedVersion = _configuration["App:MinSupportedVersion"] ?? "1.0.0";
            var latestVersion = _configuration["App:CurrentVersion"] ?? "1.0.0";
            
            var updateRequired = false;
            if (!string.IsNullOrEmpty(currentVersion))
            {
                updateRequired = IsUpdateRequired(currentVersion, minSupportedVersion);
            }

            return Ok(new VersionDto
            {
                MinSupportedVersion = minSupportedVersion,
                CurrentVersion = latestVersion,
                UpdateRequired = updateRequired
            });
        }

        private bool IsUpdateRequired(string currentVersion, string minSupportedVersion)
        {
            try
            {
                var current = new Version(currentVersion);
                var minSupported = new Version(minSupportedVersion);
                return current < minSupported;
            }
            catch
            {
                return true; // If version parsing fails, assume update is required
            }
        }
    }
}