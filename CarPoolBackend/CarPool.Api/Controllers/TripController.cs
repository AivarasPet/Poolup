using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Services;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Dto.Trips;
using Carpool.Domain.Filters;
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

        public TripController(ITripService inquiriesService, IArchivedTripService archivedTripService, IUserTokenService userTokenService, IWebCache webCache)
        {
            _tripService = inquiriesService;
            _archivedTripService = archivedTripService;
            _userTokenService = userTokenService;
            _webCache = webCache;
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] TripSaveDto tripSaveDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ErrorResponseFactory.Get(
                    Enum.CarpoolApiErrorCodes.InvalidModel, 
                    ModelState?.ToString() ?? "Invalid request data"));
            }

            if (tripSaveDto.Locations == null || !tripSaveDto.Locations.Any())
            {
                return BadRequest(ErrorResponseFactory.Get(
                    Enum.CarpoolApiErrorCodes.InvalidTripLocations, 
                    "At least two locations must be provided"));
            }

            if (tripSaveDto.Locations.Count < 2)
            {
                return BadRequest(ErrorResponseFactory.Get(
                    Enum.CarpoolApiErrorCodes.InvalidTripLocations, 
                    "At least two locations (origin and destination) must be provided"));
            }

            if (tripSaveDto.AmenityValueIds == null || !tripSaveDto.AmenityValueIds.Any())
            {
                return BadRequest(ErrorResponseFactory.Get(
                    Enum.CarpoolApiErrorCodes.InvalidModel, 
                    "At least one amenity value must be provided"));
            }

            List<TripLocation> tripLocations = tripSaveDto.Locations
               .Select((locationId, index) => new TripLocation()
               {
                   Id = locationId,
                   Priority =(byte) index
               }).ToList();

            // Validate and create amenity objects from user-selected values
            List<TripAmenity> tripAmenities = new List<TripAmenity>();
            
            foreach (var valueId in tripSaveDto.AmenityValueIds)
            {
                // Find the amenity value across all amenities
                var amenityValue = _webCache.Amenities
                    .SelectMany(a => a.Values.Select(v => new { Amenity = a, Value = v }))
                    .FirstOrDefault(av => av.Value.Id == valueId);
                
                if (amenityValue == null)
                {
                    return BadRequest(ErrorResponseFactory.Get(
                        Enum.CarpoolApiErrorCodes.InvalidModel, 
                        $"Invalid amenity value ID: {valueId}"));
                }
                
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
            
            // Validate no duplicate amenities (user can't select multiple values for same amenity)
            var duplicateAmenities = tripAmenities
                .GroupBy(ta => ta.AmenityId)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();
                
            if (duplicateAmenities.Any())
            {
                return BadRequest(ErrorResponseFactory.Get(
                    Enum.CarpoolApiErrorCodes.AmenitiesMustBeDistinct, 
                    $"Cannot select multiple values for the same amenity. Duplicate amenity IDs: {string.Join(", ", duplicateAmenities)}"));
            }

            Trip trip =
                tripSaveDto.Id > 0
                    ? new Trip(tripSaveDto.Id, tripAmenities, tripLocations)
                    {
                        
                    }
                    : new Trip(tripSaveDto.CarId, _userTokenService.UserId, tripAmenities, tripLocations)
                    {

                    };

            trip.DepartureDate = tripSaveDto.DepartureDate;
            trip.CarId = tripSaveDto.CarId;
            trip.Price = tripSaveDto.Price;
            trip.TotalSeats = tripSaveDto.TotalSeats;
            trip.Description = tripSaveDto.Description;
            trip.DriverId = _userTokenService.UserId;
            var result = await _tripService.SaveAsync(trip);

            if(!result.IsSuccess)
            {
                return BadRequest(ErrorResponseFactory.Get(result.ErrorCode!.Value));
            }

            // Get the fully populated trip data with locations and amenities
            var savedTripId = result.Result!.Id;
            var fullTripData = await _tripService.GetByIdAsync(savedTripId);
            
            if (fullTripData == null)
            {
                return BadRequest(ErrorResponseFactory.Get(
                    Enum.CarpoolApiErrorCodes.TripNotFound, 
                    "Failed to retrieve saved trip data"));
            }

            var tripDto = new TripDto
            {
                Id = fullTripData.Id,
                Description = fullTripData.Description,
                CreationDate = fullTripData.CreationDate,
                DriverId = fullTripData.DriverId,
                DepartureDate = fullTripData.DepartureDate,
                Price = fullTripData.Price,
                CarId = fullTripData.CarId,
                TotalSeats = fullTripData.TotalSeats,
                TakenSeats = fullTripData.TakenSeats,
                Status = fullTripData.Status,
                Amenities = fullTripData.TripAmenities.Select(ta => new AmenityDto
                {
                    Id = ta.AmenityId,
                    Name = ta.Name,
                    Value = ta.Value,
                    IsBoolean = ta.IsBoolean,
                    ValueName = ta.ValueName,
                    AmenityValueId = ta.AmenityValueId
                }).ToList(),
                Locations = fullTripData.TripLocations.OrderBy(tl => tl.Priority).Select(tl => new TripLocationDto
                {
                    Id = tl.Id,
                    Name = tl.Name,
                    Coordinates = tl.Coordinates ?? new CoordinatesDto { Latitude = 0.0, Longitude = 0.0 }
                }).ToList()
            };

            return Ok(tripDto);
        }

        [HttpGet]
        public async Task<ActionResult<PagedListDto<TripListItemDto>>> List([FromQuery] TripFilter tripFilter)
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
        public async Task<ActionResult<List<UserTripDto>>> GetMyUpcomingTrips()
        {
            var trips = await _tripService.GetUserUpcomingTripsAsync(_userTokenService.UserId);
            return Ok(trips);
        }

        [HttpGet("my-history")]
        public async Task<ActionResult<List<UserTripDto>>> GetMyArchivedTrips()
        {
            var trips = await _archivedTripService.GetUserArchivedTripsAsync(_userTokenService.UserId);
            return Ok(trips);
        }
    }
}
