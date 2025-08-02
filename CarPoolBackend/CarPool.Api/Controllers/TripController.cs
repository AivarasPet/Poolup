using AutoMapper;
using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Services;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Dto.Trips;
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

            // Return the saved trip directly - no round trip
            var response = BuildTripResponse(result.Result!);
            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TripSaveDto tripSaveDto)
        {
            // Ensure the ID matches
            if (tripSaveDto.Id != id || id <= 0)
            {
                return BadRequest("Trip ID mismatch or invalid ID");
            }

            var trip = BuildTripFromDto(tripSaveDto, isUpdate: true);
            var result = await _tripService.SaveAsync(trip);

            if(!result.IsSuccess)
            {
                return BadRequest(ErrorResponseFactory.Get(result.ErrorCode!.Value));
            }

            // Return the saved trip directly - no round trip
            var response = BuildTripResponse(result.Result!);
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

            // Create amenity objects from validated user-selected values
            List<TripAmenity> tripAmenities = new List<TripAmenity>();
            
            foreach (var valueId in tripSaveDto.AmenityValueIds)
            {
                // Find the amenity value across all amenities (validation ensures these exist)
                var amenityValue = _webCache.Amenities
                    .SelectMany(a => a.Values.Select(v => new { Amenity = a, Value = v }))
                    .First(av => av.Value.Id == valueId);
                
                tripAmenities.Add(new TripAmenity()
                {
                    AmenityValueId = valueId,
                    AmenityId = (int)amenityValue.Amenity.Id,
                    Value = amenityValue.Value.Value,
                    Name = amenityValue.Amenity.Name,
                    ValueName = amenityValue.Value.Name,
                    IsBoolean = amenityValue.Amenity.IsBoolean
                });
            }

            Trip trip = isUpdate
                ? new Trip(tripSaveDto.Id, tripAmenities, tripLocations)
                : new Trip(tripSaveDto.CarId, _userTokenService.UserId, tripAmenities, tripLocations);

            trip.DepartureDate = tripSaveDto.DepartureDate;
            trip.CarId = tripSaveDto.CarId;
            trip.Price = tripSaveDto.Price;
            trip.TotalSeats = tripSaveDto.TotalSeats;
            trip.Description = tripSaveDto.Description;
            trip.DriverId = _userTokenService.UserId;
            
            return trip;
        }

        private TripDto BuildTripResponse(Trip trip)
        {
            return new TripDto
            {
                Id = trip.Id,
                Description = trip.Description,
                CreationDate = trip.CreationDate,
                DriverId = trip.DriverId,
                DepartureDate = trip.DepartureDate,
                Price = trip.Price,
                CarId = trip.CarId,
                TotalSeats = trip.TotalSeats,
                TakenSeats = trip.TakenSeats,
                Status = trip.Status,
                Amenities = trip.TripAmenities.Select(ta => new AmenityDto
                {
                    Id = ta.AmenityId,
                    Name = ta.Name,
                    Value = ta.Value,
                    IsBoolean = ta.IsBoolean,
                    ValueName = ta.ValueName,
                    AmenityValueId = ta.AmenityValueId
                }).ToList(),
                Locations = trip.TripLocations.OrderBy(tl => tl.Priority).Select(tl => new TripLocationDto
                {
                    Id = tl.Id,
                    Name = tl.Name,
                    Coordinates = tl.Coordinates ?? new CoordinatesDto { Latitude = 0.0, Longitude = 0.0 }
                }).ToList()
            };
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
        [Obsolete("Use the paged version GET /api/trips/my-history/paged instead")]
        public async Task<ActionResult<List<UserTripDto>>> GetMyArchivedTrips()
        {
            var serviceResult = await _archivedTripService.GetUserArchivedTripsAsync(_userTokenService.UserId);
            var apiResult = _mapper.Map<List<UserTripDto>>(serviceResult);
            return Ok(apiResult);
        }

        [HttpGet("my-history/paged")]
        public async Task<ActionResult<PagedResponseDto<UserTripDto>>> GetMyArchivedTripsPaged([FromQuery] GetArchivedTripsQuery query)
        {
            // Set user ID from token
            query.UserId = _userTokenService.UserId;
            
            // Call application service
            var serviceResult = await _archivedTripService.GetUserArchivedTripsPagedAsync(query);
            
            // Convert Application Service DTO to API Response DTO
            var apiResult = new PagedResponseDto<UserTripDto>
            {
                Items = _mapper.Map<List<UserTripDto>>(serviceResult.Items),
                TotalCount = serviceResult.TotalCount,
                Page = serviceResult.Page,
                PageSize = serviceResult.PageSize,
                TotalPages = serviceResult.TotalPages,
                HasNext = serviceResult.HasNext,
                HasPrevious = serviceResult.HasPrevious
            };
            
            return Ok(apiResult);
        }
    }
}
