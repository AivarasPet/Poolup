using Carpool.Application.Interfaces;
using Carpool.Domain.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;

namespace CarPool.Api.Controllers
{
    [Route("api/maps")]
    [ApiController]
    [Authorize]
    public class MapsController : ControllerBase
    {
        private readonly IMapsClient _mapsClient;
        public MapsController(IMapsClient mapsClient)
        {
            _mapsClient = mapsClient;
        }

        [HttpGet("location-predictions")]
        public async Task<ActionResult> GetLocationPredictions(string value)
        {
            return await _mapsClient.GetLocationPredictions(value);
        }

        [HttpGet("readable-address")]
        public async Task<ActionResult> GetReadableAddress([FromQuery] LatLngDto latLng)
        {
            return await _mapsClient.GetReadableAddress(latLng);
        }

        [HttpGet("place-details")]
        public async Task<ActionResult> GetPlaceDetails(string placeId)
        {
            return await _mapsClient.GetPlaceDetails(placeId);
        }

        [HttpGet("route-estimation")]
        public async Task<ActionResult> GetRouteEstimation([FromQuery] List<LatLngDto> points)
        {
            return await _mapsClient.GetRouteEstimation(points);
        }
    }
}
