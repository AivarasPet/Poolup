using Carpool.Application.Interfaces;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Filters;
using CarPool.Api.DTOs.Trip;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
                        DestinationLocationId = tripSaveDto.DestinationLocationId,
                        DepartureLocationId = tripSaveDto.DepartureLocationId,
                    }
                    : new Trip(tripSaveDto.CarId, tripSaveDto.DriverId)
                    {
                        DestinationLocationId = tripSaveDto.DestinationLocationId,
                        DepartureLocationId = tripSaveDto.DepartureLocationId,
                    };

            trip.DepartureDate = tripSaveDto.DepartureDate;
            trip.CreationDate = tripSaveDto.CreationDate;
            trip.BaggageAllowed = tripSaveDto.BaggageAllowed;
            trip.CarId = tripSaveDto.CarId;
            trip.ConversationsAllowed = tripSaveDto.ConversationsAllowed;
            trip.GenderAmenity = tripSaveDto.GenderAmenity;
            trip.IsMusicPlayed = tripSaveDto.IsMusicPlayed;
            trip.PetsAllowed = tripSaveDto.PetsAllowed;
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
                DepartureLocationId = tripDomainObject.DepartureLocationId,
                DestinationLocationId = tripDomainObject.DestinationLocationId,
                DepartureDate = tripDomainObject.DepartureDate,
                Price = tripDomainObject.Price,
                CarId = tripDomainObject.CarId!.Value,
                TotalSeats = tripDomainObject.TotalSeats,
                TakenSeats = tripDomainObject.TakenSeats,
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
