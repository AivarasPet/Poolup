using Carpool.Application.Interfaces;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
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
        private readonly IUserTokenService _userTokenService;

        public TripController(ITripService inquiriesService, IUserTokenService userTokenService)
        {
            _tripService = inquiriesService;
            _userTokenService = userTokenService;
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] TripSaveDto tripSaveDto)
        {
            List<TripLocation> tripLocations = tripSaveDto.Locations.Select(q => new TripLocation() {
                Id = q.LocationId,
                Priority = q.Priority,
            }).ToList();

            List<TripAmenity> tripAmenities = tripSaveDto.Amenities.Select(q => new TripAmenity()
            {
                AmenityValueId = q.AmenityValueId,
            }).ToList();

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
            trip.Status = tripSaveDto.Status;
            trip.TotalSeats = tripSaveDto.TotalSeats;

            trip.DriverId = _userTokenService.UserId;
            var result = await _tripService.SaveAsync(trip);

            if(!result.IsSuccess)
            {
                return BadRequest(ErrorResponseFactory.Get(result.ErrorCode!.Value));
            }

            tripSaveDto.Id = trip.Id;
            return Ok(tripSaveDto);
        }

        [HttpGet]
        public async Task<ActionResult<PagedListDto<TripListItemDto>>> List([FromQuery] TripFilter tripFilter)
        {
            PagedListDto<Trip> fetchedItems = await _tripService.SearchAsync(
                tripFilter
            );

            List<TripListItemDto> list = fetchedItems
                .Data
                .Select(q => new TripListItemDto() {
                    Id = q.Id,
                    CreationDate = q.CreationDate,
                    DriverName = q.DriverName,
                    Price = q.Price,
                    Locations = q.TripLocations.Select(l => new TripLocationDto()
                    {
                        Id = l.Id,
                        Name = l.Name,
                        Priority = l.Priority,
                    }).ToList(),
                    Amenities = q.TripAmenities.Select(a => new AmenityDto()
                    {
                        Id = a.AmenityId,
                        Name = a.Name,
                        IsBoolean = a.IsBoolean,
                        Value = a.Value,
                    }).ToList(),
                })
                .ToList();

            PagedListDto<TripListItemDto> pagedTrips = new PagedListDto<TripListItemDto>()
            {
                Data = list,
                CurrentPage = fetchedItems.CurrentPage,
                PageSize = fetchedItems.PageSize,
                TotalCount = fetchedItems.TotalCount,
                TotalPages = fetchedItems.TotalPages,
            };

            return Ok(pagedTrips);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TripDto>> GetById(int id)
        {
            var tripDomainObject = await _tripService.GetByIdAsync(id);

            if (tripDomainObject == null)
            {
                return NotFound();
            }

            TripDto trip = new()
            {
                Id = tripDomainObject.Id,
                CreationDate = tripDomainObject.CreationDate,
                DriverId = tripDomainObject.DriverId,
                DepartureDate = tripDomainObject.DepartureDate,
                Price = tripDomainObject.Price,
                CarId = tripDomainObject.CarId!.Value,
                TotalSeats = tripDomainObject.TotalSeats,
                TakenSeats = tripDomainObject.TakenSeats,
                Description = tripDomainObject.Description,
                Status = tripDomainObject.Status,

                Locations = tripDomainObject.TripLocations.Select(q => new TripLocationDto()
                {
                    Id = q.Id,
                    Name = q.Name,
                    Priority = q.Priority,
                }).ToList(),
                Amenities = tripDomainObject.TripAmenities.Select(q => new AmenityDto()
                {
                    Id = q.AmenityId,
                    Name = q.Name,
                    IsBoolean = q.IsBoolean,
                    Value = q.Value,
                }).ToList(),
            };

            return Ok(trip);
        }
    }
}
