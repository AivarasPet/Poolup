using CarPool.Api.DTOs;
using CarPool.Api.DTOs.Car;
using CarPool.Api.Mappers;
using Carpool.Application.Interfaces;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum;
using Carpool.Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarPool.Api.Controllers;

[Route("api/cars")]
[ApiController]
[Authorize]
public class CarController(ICarService carService, IUserTokenService userTokenService)
    : ControllerBase
{
    private readonly ICarService _carService = carService;
    private readonly IUserTokenService _userTokenService = userTokenService;

    [HttpPost]
    public async Task<IActionResult> Save([FromBody] CarSaveDto carSaveDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(
                ErrorResponseFactory.Get(Enum.CarpoolApiErrorCodes.InvalidModel, ModelState?.ToString() ?? "")
            );
        }

        var userCarCount = await _carService.GetCountAsync(_userTokenService.UserId);

        if (userCarCount >= 15)
        {
            return BadRequest(ErrorResponseFactory.Get(SystemErrorCodes.MaximumNumberOfCarsAdded));
        }

        var car = new Car()
        {
            LicenseNumber = carSaveDto.LicenseNumber,
            Maker = carSaveDto.Maker,
            Model = carSaveDto.Model,
            Year = carSaveDto.Year,
            Color = carSaveDto.Color,
            UserId = _userTokenService.UserId,
        };

        var createdCar = await _carService.SaveAsync(car);

        return Ok(createdCar);
    }

    [HttpGet]
    public async Task<ActionResult<List<ClassifierDto>>> GetUserCars()
    {
        var fetchedItems = await _carService.SearchAsync(
            new CarFilter() { UserId = _userTokenService.UserId, IsDeleted = false }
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
