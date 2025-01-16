using Carpool.Application.Interfaces;
using Carpool.Domain.Dto;
using Carpool.Infrastructure.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Net;

public class GoogleMapsClient : IMapsClient
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly GoogleMapsOptions _options;

    public GoogleMapsClient(IHttpClientFactory httpClientFactory, IOptions<GoogleMapsOptions> options)
    {
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
    }

    public async Task<ContentResult> GetLocationPredictions(string value)
    {
        try
        {
            var queryParams = new Dictionary<string, string>
            {
                { "key", _options.ApiKey },
                { "language", "lt" },
                { "input", value },
                { "components", "country:lt" }
            };

            var client = _httpClientFactory.CreateClient("GoogleMaps");
            var response = await client.GetAsync(QueryBuilder("https://maps.googleapis.com/maps/api/place/autocomplete/json", queryParams));
            var content = await response.Content.ReadAsStringAsync();

            return new ContentResult
            {
                Content = content,
                ContentType = response.Content.Headers.ContentType?.ToString(),
                StatusCode = (int)response.StatusCode
            };
        }
        catch (Exception ex)
        {
            return new ContentResult
            {
                Content = "UnexpectedError",
                StatusCode = (int)HttpStatusCode.BadRequest
            };
        }
    }

    public async Task<ActionResult> GetReadableAddress(LatLngDto latLng)
    {
        try
        {
            var queryParams = new Dictionary<string, string>
            {
                { "key", _options.ApiKey },
                { "language", "lt" },
                { "latlng", latLng.ToString() },
                { "result_type", "street_address" }
            };

            var client = _httpClientFactory.CreateClient("GoogleMaps");
            var response = await client.GetAsync(QueryBuilder("https://maps.googleapis.com/maps/api/geocode/json", queryParams));
            return await PrepareResponse(response);
        }
        catch (Exception ex)
        {
            return new BadRequestObjectResult(ex.Message);
        }
    }

    public async Task<ActionResult> GetPlaceDetails(string placeId)
    {
        try
        {
            var queryParams = new Dictionary<string, string>
            {
                { "key", _options.ApiKey },
                { "language", "lt" },
                { "place_id", placeId },
                { "fields", "address_components,geometry" }
            };

            var client = _httpClientFactory.CreateClient("GoogleMaps");
            var response = await client.GetAsync(QueryBuilder("https://maps.googleapis.com/maps/api/place/details/json", queryParams));
            return await PrepareResponse(response);
        }
        catch (Exception ex)
        {
            return new BadRequestObjectResult(ex.Message);
        }
    }

    public async Task<ActionResult> GetRouteEstimation(List<LatLngDto> points)
    {
        if (points == null || points.Count < 2)
        {
            return new BadRequestObjectResult("At least two points are required for route estimation.");
        }

        try
        {
            var origin = points[0];
            var destination = points[^1];

            var queryParams = new Dictionary<string, string>
            {
                { "key", _options.ApiKey },
                { "language", "lt" },
                { "origins", origin.ToString() },
                { "destinations", destination.ToString() }
            };

            var client = _httpClientFactory.CreateClient("GoogleMaps");
            var response = await client.GetAsync(QueryBuilder("https://maps.googleapis.com/maps/api/distancematrix/json", queryParams));
            return await PrepareResponse(response);
        }
        catch (Exception ex)
        {
            return new BadRequestObjectResult(ex.Message);
        }
    }

    private string QueryBuilder(string baseUrl, Dictionary<string, string> queryParams)
    {
        var queryString = string.Join("&", queryParams.Select(kv => $"{kv.Key}={Uri.EscapeDataString(kv.Value)}"));
        return $"{baseUrl}?{queryString}";
    }

    private async Task<ActionResult> PrepareResponse(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            return new ContentResult
            {
                Content = content,
                ContentType = response.Content.Headers.ContentType?.ToString(),
                StatusCode = (int)response.StatusCode
            };
        }

        return new StatusCodeResult((int)response.StatusCode);
    }
}
