using CarPool.Api.DTOs.Trip;
using Carpool.Application.Interfaces;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CarPool.Api.Mappers;

namespace CarPool.Api.Controllers
{
    [Route("api/trips")]
    [ApiController]
    [Authorize]
    public partial class TripController : ControllerBase
    {
        private readonly ITripService _tripService;
        private readonly IUserTokenService _userTokenService;

        public TripController(ITripService inquiriesService, IUserTokenService userTokenService)
        {
            _tripService = inquiriesService;
            _userTokenService = userTokenService;
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] TripSaveDto tripSaveDto)
        {
            Trip trip =
                tripSaveDto.Id != null
                    ? new Trip(tripSaveDto.Id.Value)
                    {
                        DestinationCity = tripSaveDto.DestinationCity,
                        OriginCity = tripSaveDto.OriginCity,
                    }
                    : new Trip(tripSaveDto.CarId, tripSaveDto.DriverId)
                    {
                        DestinationCity = tripSaveDto.DestinationCity,
                        OriginCity = tripSaveDto.OriginCity,
                    };

            trip.DepartureDate = tripSaveDto.DepartureDate;
            trip.DestinationCity = tripSaveDto.DestinationCity;
            trip.DestinationAddress = tripSaveDto.DestinationAddress;
            trip.DestinationLatitude = tripSaveDto.DestinationLatitude;
            trip.DestinationLongitude = tripSaveDto.DestinationLongitude;
            trip.CreationDate = tripSaveDto.CreationDate;
            trip.BaggageAllowed = tripSaveDto.BaggageAllowed;
            trip.CarId = tripSaveDto.CarId;
            trip.ConversationsAllowed = tripSaveDto.ConversationsAllowed;
            trip.GenderAmenity = tripSaveDto.GenderAmenity;
            trip.IsMusicPlayed = tripSaveDto.IsMusicPlayed;
            trip.OriginAddress = tripSaveDto.OriginAddress;
            trip.OriginCity = tripSaveDto.OriginCity;
            trip.OriginLatitude = tripSaveDto.OriginLatitude;
            trip.OriginLongitude = tripSaveDto.OriginLongitude;
            trip.PetsAllowed = tripSaveDto.PetsAllowed;
            trip.PickupRadiusInMeters = tripSaveDto.PickupRadiusInMeters;
            trip.Price = tripSaveDto.Price;
            trip.SmokingAllowed = tripSaveDto.SmokingAllowed;
            trip.Status = tripSaveDto.Status;
            trip.TakenSeats = tripSaveDto.TakenSeats;
            trip.TotalSeats = tripSaveDto.TotalSeats;

            trip.DriverId = _userTokenService.UserId;
            var result = await _tripService.SaveAsync(trip);

            if (result.ErrorCode != null)
            {
                return BadRequest(ErrorResponseFactory.Get(result.ErrorCode.Value));
            } 

            TripDto tripDto = new() { Id = trip.Id };

            return Ok(tripDto);
        }

        [HttpGet]
        public async Task<ActionResult<List<TripListItemDto>>> List()
        {
            IEnumerable<Trip> fetchedItems = await _tripService.SearchAsync(
                new TripFilter() { DriverId = _userTokenService.UserId }
            );

            List<TripListItemDto> list = fetchedItems
                .OrderByDescending(q => q.CreationDate)
                .Select(q => new TripListItemDto() { Id = q.Id, CreationDate = q.CreationDate })
                .ToList();

            return Ok(list);
        }
    }
}
