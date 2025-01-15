using CarPool.Api.DTOs.Trip;
using Carpool.Application.Interfaces;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CarPool.Api.Mappers;
using Carpool.Domain.Dto;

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
        public async Task<IActionResult> Save([FromBody] TripDto tripSaveDto)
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
            trip.DestinationAddress = tripSaveDto.DestinationLocation.Address;
            trip.DestinationLatitude = tripSaveDto.DestinationLocation.LatLng.Latitude;
            trip.DestinationLongitude = tripSaveDto.DestinationLocation.LatLng.Longitude;
            trip.CreationDate = tripSaveDto.CreationDate;
            trip.BaggageAllowed = tripSaveDto.BaggageAllowed;
            trip.CarId = tripSaveDto.CarId;
            trip.ConversationsAllowed = tripSaveDto.ConversationsAllowed;
            trip.GenderAmenity = tripSaveDto.GenderAmenity;
            trip.IsMusicPlayed = tripSaveDto.IsMusicPlayed;
            trip.OriginAddress = tripSaveDto.OriginLocation.Address;
            trip.OriginCity = tripSaveDto.OriginCity;
            trip.OriginLatitude = tripSaveDto.OriginLocation.LatLng.Latitude;
            trip.OriginLongitude = tripSaveDto.DestinationLocation.LatLng.Longitude;
            trip.PetsAllowed = tripSaveDto.PetsAllowed;
            trip.PickupRadiusInMeters = tripSaveDto.PickupRadiusInMeters;
            trip.Price = tripSaveDto.Price;
            trip.SmokingAllowed = tripSaveDto.SmokingAllowed;
            trip.Status = tripSaveDto.Status;
            trip.TakenSeats = tripSaveDto.TakenSeats;
            trip.TotalSeats = tripSaveDto.TotalSeats;

            trip.DriverId = _userTokenService.UserId;
            var result = await _tripService.SaveAsync(trip);

            tripSaveDto.Id = trip.Id;
            return Ok(tripSaveDto);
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

        [HttpGet("{id}")]
        public async Task<ActionResult<TripDto>> GetById(int id)
        {
            var tripDomainObject = await _tripService.GetByIdAsync(id);

            TripDto trip = new()
            {
                Id = tripDomainObject.Id,
                CreationDate = tripDomainObject.CreationDate,
                DriverId = tripDomainObject.DriverId,
                OriginCity = tripDomainObject.OriginCity,
                DestinationCity = tripDomainObject.DestinationCity,
                OriginLocation = new DTOs.AppLocationDataDto()
                {
                    Address = tripDomainObject.OriginAddress,
                    LatLng = new LatLngDto()
                    {
                        Latitude = tripDomainObject.OriginLatitude,
                        Longitude = tripDomainObject.OriginLongitude
                    }
                },
                DestinationLocation = new DTOs.AppLocationDataDto()
                {
                    Address = tripDomainObject.DestinationAddress,
                    LatLng = new LatLngDto()
                    {
                        Latitude = tripDomainObject.DestinationLatitude,
                        Longitude = tripDomainObject.DestinationLongitude
                    }
                },
                DepartureDate = tripDomainObject.DepartureDate,
                Price = tripDomainObject.Price,
                CarId = tripDomainObject.CarId!.Value,
                TotalSeats = tripDomainObject.TotalSeats,
                TakenSeats = tripDomainObject.TakenSeats,
                PickupRadiusInMeters = tripDomainObject.PickupRadiusInMeters,
                Description = tripDomainObject.Description,
                Status = tripDomainObject.Status,
                GenderAmenity = tripDomainObject.GenderAmenity,
                PetsAllowed = tripDomainObject.PetsAllowed,
                IsMusicPlayed = tripDomainObject.IsMusicPlayed,
                BaggageAllowed = tripDomainObject.BaggageAllowed,
                SmokingAllowed = tripDomainObject.SmokingAllowed,
                ConversationsAllowed = tripDomainObject.ConversationsAllowed
            };

            return Ok(trip);
        }
    }
}
