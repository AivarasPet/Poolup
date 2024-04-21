using Carpool.Application.Interfaces;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;
using CarPool.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InquiryAPI.Controllers
{
    [Route("trips")]
    [ApiController]
    [Authorize]
    public partial class TripsController : ControllerBase
    {
        private readonly ITripService _inquiriesService;
        private readonly IUserTokenService _userTokenService;
        public TripsController(ITripService inquiriesService, IUserTokenService userTokenService)
        {
            _inquiriesService = inquiriesService;
            _userTokenService = userTokenService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateNew([FromBody] TripSaveDto tripSaveDto)
        {
            Trip trip = new(tripSaveDto.Description, _userTokenService.UserId);
            trip = await _inquiriesService.SaveAsync(trip);

            TripDto inquiryDTO = new()
            {
                Id = trip.Id,
                Message = trip.Description,
                CreationDate = trip.CreationDate,
            };

            return Ok(inquiryDTO);
        }

        [HttpGet]
        public async Task<ActionResult<List<TripListItemDto>>> List()
        {
            IEnumerable<Trip> fetchedItems = await _inquiriesService
                .SearchAsync(new TripSearchPredicate() { UserId = _userTokenService.UserId });

            List<TripListItemDto> list = fetchedItems
                .OrderByDescending(q => q.CreationDate)
                .Select(q => new TripListItemDto()
                {
                    Id = q.Id,
                    CreationDate = q.CreationDate,
                })
                .ToList();

            return Ok(list);
        }
    }
}