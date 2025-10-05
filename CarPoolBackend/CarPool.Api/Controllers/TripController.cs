using AutoMapper;
using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Services;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum;
using Carpool.Application.DTOs;
using Carpool.Application.DTOs.Trips;
using Carpool.Application.Queries;
using CarPool.Api.DTOs.Responses;
using CarPool.Api.DTOs.Trip;
using CarPool.Api.Mappers;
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
        private readonly IArchivedTripService _archivedTripService;
        private readonly IUserTokenService _userTokenService;
        private readonly IWebCache _webCache;
        private readonly IMapper _mapper;

        public TripController(ITripService inquiriesService, IArchivedTripService archivedTripService, IUserTokenService userTokenService, IWebCache webCache, IMapper mapper)
        {
            _tripService = inquiriesService;
            _archivedTripService = archivedTripService;
            _userTokenService = userTokenService;
            _webCache = webCache;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TripSaveDto tripSaveDto)
        {
            // Ensure this is a create operation (no ID)
            if (tripSaveDto.Id > 0)
            {
                return BadRequest("Use PUT endpoint to update existing trips");
            }

            var trip = BuildTripFromDto(tripSaveDto, isUpdate: false);
            var result = await _tripService.SaveAsync(trip);

            if(!result.IsSuccess)
            {
                return BadRequest(ErrorResponseFactory.Get(result.ErrorCode!.Value));
            }

            // Return the saved trip using GetById functionality (reuse same method)
            var response = await _tripService.GetViewByIdAsync(result.Result!.Id);
            return Ok(response);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateFromBody([FromBody] TripSaveDto tripSaveDto)
        {
            // Ensure this is an update operation (has ID)
            if (tripSaveDto.Id <= 0)
            {
                return BadRequest("Trip ID is required for update. Use POST to create new trips.");
            }

            var trip = BuildTripFromDto(tripSaveDto, isUpdate: true);
            var result = await _tripService.SaveAsync(trip);

            if(!result.IsSuccess)
            {
                return BadRequest(ErrorResponseFactory.Get(result.ErrorCode!.Value));
            }

            // Return the saved trip using GetById functionality (reuse same method)
            var response = await _tripService.GetViewByIdAsync(result.Result!.Id);
            return Ok(response);
        }

        private Trip BuildTripFromDto(TripSaveDto tripSaveDto, bool isUpdate)
        {
            List<TripLocation> tripLocations = tripSaveDto.Locations
               .Select((locationId, index) => new TripLocation()
               {
                   Id = locationId,
                   Priority =(byte) index
               }).ToList();

            // Create amenity objects from validated user-selected values (remove duplicates)
            List<TripAmenity> tripAmenities = tripSaveDto.Amenities
                .Distinct()
                .Select(amenity => new TripAmenity()
                {
                    Amenity = amenity
                })
                .ToList();

            Trip trip = isUpdate
                ? new Trip(tripSaveDto.Id, tripAmenities, tripLocations)
                : new Trip(tripSaveDto.CarId, _userTokenService.UserId, tripAmenities, tripLocations);

            trip.DepartureDate = DateTime.SpecifyKind(tripSaveDto.DepartureDate, DateTimeKind.Utc);
            trip.CarId = tripSaveDto.CarId;
            trip.Price = tripSaveDto.Price;
            trip.TotalSeats = tripSaveDto.TotalSeats;
            trip.Description = tripSaveDto.Description;
            trip.DriverId = _userTokenService.UserId;
            
            return trip;
        }


        [HttpGet]
        public async Task<ActionResult<PagedListDto<TripListItemDto>>> List([FromQuery] SearchTripsQuery tripFilter)
        {
            PagedListDto<TripListItemDto> pagedTrips = await _tripService.SearchAsync(
                tripFilter
            );

            return Ok(pagedTrips);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TripViewDto>> GetById(int id)
        {
            var trip = await _tripService.GetViewByIdAsync(id);

            if (trip == null)
            {
                // Fallback to archived trips
                trip = await _archivedTripService.GetViewByIdAsync(id, _userTokenService.UserId);
                
                if (trip == null)
                {
                    return NotFound();
                }
            }

            return Ok(trip);
        }

        [HttpGet("archived/{id}")]
        public async Task<ActionResult<TripViewDto>> GetArchivedById(int id)
        {
            var trip = await _archivedTripService.GetViewByIdAsync(id, _userTokenService.UserId);

            if (trip == null)
            {
                return NotFound();
            }

            return Ok(trip);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _tripService.DeleteAsync(id, _userTokenService.UserId);

            return Ok();
        }

        [HttpGet("my-upcoming")]
        public async Task<ActionResult<MyUpcomingTripsDto>> GetMyUpcomingTrips()
        {
            var trips = await _tripService.GetMyUpcomingTripsAsync(_userTokenService.UserId);
            return Ok(trips);
        }

        [HttpGet("my-history")]
        public async Task<ActionResult<PagedResponseDto<TripListItemDto>>> GetMyArchivedTripsPaged([FromQuery] GetArchivedTripsQuery query)
        {
            // Set user ID from token
            query.UserId = _userTokenService.UserId;
            
            // Call application service
            var serviceResult = await _archivedTripService.GetUserArchivedTripsPagedAsync(query);
            
            // Convert Application Service DTO to API Response DTO using AutoMapper
            var apiResult = _mapper.Map<PagedResponseDto<TripListItemDto>>(serviceResult);
            
            return Ok(apiResult);
        }
    }
}
