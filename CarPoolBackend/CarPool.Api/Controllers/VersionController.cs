using CarPool.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;

namespace CarPool.Api.Controllers
{
    [ApiController]
    [Route("api/version")]
    public class VersionController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public VersionController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("min-supported-version")]
        public ActionResult<VersionDto> GetMinSupportedVersion([FromQuery, BindRequired] string currentVersion)
        {
            var minSupportedVersion = _configuration["App:MinSupportedVersion"] ?? "1.0.0";
            
            var updateRequired = IsUpdateRequired(currentVersion, minSupportedVersion);

            return Ok(new VersionDto(minSupportedVersion, updateRequired));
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