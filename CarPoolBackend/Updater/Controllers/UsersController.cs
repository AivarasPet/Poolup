using Carpool.Application.Interfaces;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.SearchPredicates;
using Microsoft.AspNetCore.Mvc;

namespace Updater.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        public class UserDto
        {
            public required string Username { get; set; }
            public required string Password { get; set; }
            public required string PhoneNumber { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> AddNewUser([FromBody] UserDto userDTO)
        {
            IEnumerable<User> searchResult = await _userService.SearchAsync(
                new UserFilter() { Username = userDTO.Username }
            );

            if (searchResult.Any())
            {
                throw new NotSupportedException();
            }

            User user = new User() { Username = userDTO.Username, Password = userDTO.Password, PhoneNumber = userDTO.PhoneNumber };

            await _userService.SaveAsync(user);

            return Ok();
        }
    }
}
