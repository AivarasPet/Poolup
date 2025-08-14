using AutoMapper;
using Carpool.Application.Interfaces.Services;
using Carpool.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarPool.Api.Controllers
{
    [Route("api/locations")]
    [ApiController]
    [Authorize]
    public class LocationController : ControllerBase
    {
        private readonly ILocationService _locationService;
        private readonly IMapper _mapper;

        public LocationController(ILocationService locationService, IMapper mapper)
        {
            _locationService = locationService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<LocationDto>>> Get()
        {
            var serviceResult = await _locationService.GetList();
            var apiResult = _mapper.Map<List<LocationDto>>(serviceResult);
            return Ok(apiResult);
        }
    }
}
