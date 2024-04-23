using Carpool.Application.Interfaces;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;
using CarPool.Api.DTOs;
using CarPool.Api.DTOs.Car;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarPool.Api.Controllers;

[Route("cars")]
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
        Car car = carSaveDto.Id != null
            ? new Car(carSaveDto.Id.Value, carSaveDto.Maker, carSaveDto.Model, carSaveDto.Year)
            : new Car(carSaveDto.Maker, carSaveDto.Model, carSaveDto.Year);

        car = await _carService.SaveAsync(car);

        return Ok(car);
    }

    [HttpGet("list")]
    public async Task<ActionResult<List<ClassifierDto>>> GetUserCars()
    {
        IEnumerable<Car> fetchedItems = await _carService
            .SearchAsync(new CarSearchPredicate() { UserId = _userTokenService.UserId, IsDeleted = false }) ;

        List<ClassifierDto> list = fetchedItems
            .Select(q => new ClassifierDto()
            {
                Id = q.Id,
                Name = q.Maker + " " + q.Model,
            })
            .ToList();

        return Ok(list);
    }
}

