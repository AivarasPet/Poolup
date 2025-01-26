using Carpool.Application.Interfaces;
using Carpool.Application.Objects;
using Carpool.Application.Services;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Infrastructure.Options;
using Carpool.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace CarPool.Api.Controllers
{
    [Route("api/maps")]
    [ApiController]
    [Authorize]
    public class MapsController : ControllerBase
    {
        private readonly IMapsClient _mapsClient;
        private readonly LocationPredictionQueue _locationPredictionQueue;
        private readonly GoogleMapsResponseCacheService _cacheService;
        private const int _locationPredictionsCacheExpirationInHours = 24;

        public MapsController(IMapsClient mapsClient, GoogleMapsResponseCacheService cacheService, LocationPredictionQueue locationPredictionQueue)
        {
            _mapsClient = mapsClient;
            _cacheService = cacheService;
            _locationPredictionQueue = locationPredictionQueue;
        }

        [HttpGet("location-predictions")]
        public async Task<ActionResult> GetLocationPredictions(string input)
        {
            var cacheKey = $"{LocationPredictionPredictionSettings.LocationPredictionsCachePrefix}{input}";
            if (_cacheService.GetResponse<string>(cacheKey) is string cachedResponse)
            {
                return new ContentResult
                {
                    Content = cachedResponse,
                    StatusCode = (int)HttpStatusCode.OK
                };
            }

            var result = await _mapsClient.GetLocationPredictions(input);

            if (result != null && result.Content != null)
            {
                string cacheValue = result.Content;

                _locationPredictionQueue.Enqueue(new LocationPrediction()
                {
                    LastUpdate = DateTime.UtcNow,
                    Key = input,
                    Prediction = cacheValue
                });

                _cacheService.SetResponse(cacheKey, cacheValue, TimeSpan.FromHours(_locationPredictionsCacheExpirationInHours));
                return result;
            }
            else
            {
                return BadRequest("Response was null");
            }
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
