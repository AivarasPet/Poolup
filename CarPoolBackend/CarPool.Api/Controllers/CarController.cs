using AutoMapper;
using CarPool.Api.DTOs;
using CarPool.Api.DTOs.Car;
using CarPool.Api.DTOs.Responses;
using CarPool.Api.Mappers;
using Carpool.Application.DTOs;
using Carpool.Application.Interfaces;
using Carpool.Domain.DomainObjects;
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
            return BadRequest("Maximum number of cars (15) reached");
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

        List<CarPool.Api.DTOs.Car.CarDto> cars = fetchedItems
            .Select(q => new CarPool.Api.DTOs.Car.CarDto()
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

    [HttpPut("{id}")]
    public async Task<ActionResult<CarPool.Api.DTOs.Car.CarDto>> Update([FromRoute] int id, [FromBody] CarUpdateDto carUpdateDto)
    {
        // Get the existing car to ensure it belongs to the user
        var existingCar = await _carService.GetByIdAsync(id, _userTokenService.UserId);
        if (existingCar == null)
        {
            return NotFound($"Car with ID {id} for user not found.");
        }

        // Create a car domain object with only the color updated
        var carToUpdate = new Car(id)
        {
            LicenseNumber = existingCar.LicenseNumber,
            Maker = existingCar.Maker,
            Model = existingCar.Model,
            Year = existingCar.Year,
            Color = carUpdateDto.Color,
            UserId = existingCar.UserId
        };

        // Update the car
        var updatedCar = await _carService.UpdateAsync(id, _userTokenService.UserId, carToUpdate);
        if (updatedCar == null)
        {
            return NotFound($"Car with ID {id} for user not found.");
        }

        // Convert to response DTO
        var response = new CarPool.Api.DTOs.Car.CarDto
        {
            Id = updatedCar.Id,
            LicenseNumber = updatedCar.LicenseNumber,
            Maker = updatedCar.Maker,
            Model = updatedCar.Model,
            Year = updatedCar.Year,
            Color = updatedCar.Color
        };

        return Ok(response);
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
