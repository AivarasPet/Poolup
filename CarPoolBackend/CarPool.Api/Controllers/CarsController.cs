using CarPool.Api.DTOs;
using CarPool.Api.DTOs.Car;
using Carpool.Application.Interfaces;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CarPool.Api.Mappers;

namespace CarPool.Api.Controllers;

[Route("api/cars")]
[ApiController]
[Authorize]
public class CarsController : ControllerBase
{
    private readonly ICarService _carService;
    private readonly IUserTokenService _userTokenService;

    public CarsController(ICarService carService, IUserTokenService userTokenService)
    {
        _carService = carService;
        _userTokenService = userTokenService;
    }

    [HttpPost]
    public async Task<IActionResult> Save([FromBody] CarSaveDto carSaveDto)
    {
        // pratestuot ar be annotationiu validuoja
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userCarCount = await _carService.GetCountAsync(_userTokenService.UserId);

        if (userCarCount >= 15)
        {
            return BadRequest("User has reached the maximum number of cars."); // custom exception. gauti error objekca
        }

        var car = new Car()
        {
            LicenseNumber = carSaveDto.LicenseNumber,
            Maker = carSaveDto.Maker,
            Model = carSaveDto.Model,
            Year = carSaveDto.Year,
            UserId = _userTokenService.UserId,
        };

        var createdCar = await _carService.SaveAsync(car);

        return Ok(createdCar);
    }

    [HttpGet("list")]
    public async Task<ActionResult<List<ClassifierDto>>> GetUserCars()
    {
        IEnumerable<Car> fetchedItems = await _carService.SearchAsync(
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
            })
            .ToList();

        return Ok(cars);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        Car? car = await _carService.GetByIdAsync(id, _userTokenService.UserId);
        if (car == null)
        {
            return NotFound($"Car with ID {id} for user not found.");
        }

        await _carService.DeleteAsync(id);

        return Ok();
    }
}
