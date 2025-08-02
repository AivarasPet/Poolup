using AutoMapper;
using CarPool.Api.DTOs;
using CarPool.Api.DTOs.Car;
using CarPool.Api.DTOs.Responses;
using CarPool.Api.Mappers;
using Carpool.Application.DTOs;
using Carpool.Application.Interfaces;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum;
using Carpool.Application.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarPool.Api.Controllers;

[Route("api/cars")]
[ApiController]
[Authorize]
public class CarController(ICarService carService, IUserTokenService userTokenService, IMapper mapper)
    : ControllerBase
{
    private readonly ICarService _carService = carService;
    private readonly IUserTokenService _userTokenService = userTokenService;
    private readonly IMapper _mapper = mapper;

    [HttpPost]
    public async Task<ActionResult<CarResponseDto>> Create([FromBody] CarSaveDto carSaveDto)
    {
        var userCarCount = await _carService.GetCountAsync(_userTokenService.UserId);

        if (userCarCount >= 15)
        {
            return BadRequest(ErrorResponseFactory.Get(SystemErrorCodes.MaximumNumberOfCarsAdded));
        }

        // Convert API DTO to Application Command DTO
        var command = _mapper.Map<SaveCarCommand>(carSaveDto);
        command.UserId = _userTokenService.UserId;

        // Call application service
        var serviceDto = await _carService.SaveAsync(command);
        
        // Convert Application Service DTO to API Response DTO
        var apiResponse = _mapper.Map<CarResponseDto>(serviceDto);

        return Ok(apiResponse);
    }

    [HttpGet]
    public async Task<ActionResult<List<ClassifierDto>>> GetUserCars()
    {
        var fetchedItems = await _carService.SearchAsync(
            new GetCarsQuery() { UserId = _userTokenService.UserId, IsDeleted = false }
        );

        List<CarDto> cars = fetchedItems
            .Select(q => new CarDto()
            {
                Id = q.Id,
                LicenseNumber = q.LicenseNumber,
                Maker = q.Maker,
                Model = q.Model,
                Year = q.Year,
                Color = q.Color,
            })
            .ToList();

        return Ok(cars);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var car = await _carService.GetByIdAsync(id, _userTokenService.UserId);
        if (car == null)
        {
            return NotFound($"Car with ID {id} for user not found.");
        }

        await _carService.DeleteAsync(id);

        return NoContent();
    }
}
