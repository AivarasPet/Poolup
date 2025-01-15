using Carpool.Domain.Dto;
using Microsoft.AspNetCore.Mvc;

namespace Carpool.Application.Interfaces
{
    public interface IMapsClient
    {
        Task<ActionResult> GetLocationPredictions(string value);
        Task<ActionResult> GetPlaceDetails(string placeId);
        Task<ActionResult> GetReadableAddress(LatLngDto latLng);
        Task<ActionResult> GetRouteEstimation(List<LatLngDto> points);
    }
}