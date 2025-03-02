using Carpool.Domain.Filters;
using Microsoft.AspNetCore.Mvc;
using Updater.Seed;
using static Updater.Controllers.UsersController;

namespace Updater.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class SeederController : ControllerBase
    {
        private readonly Seeder _seeder;

        public SeederController(Seeder seeder)
        {
            _seeder = seeder;
        }

        [HttpPost]
        public async Task<IActionResult> Seed()
        {
            await _seeder.SeedData();

            return Ok();
        }
    }
}
