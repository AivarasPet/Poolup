using Carpool.Application.Interfaces;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Filters;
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

        // [HttpPost]
        // public async Task<IActionResult> AddNewUser([FromBody] UserDto userDTO)
        // {
        //     IEnumerable<User> searchResult = await _userService.SearchAsync(
        //         new UserFilter() { Username = userDTO.Username }
        //     );

        //     if (searchResult.Any())
        //     {
        //         throw new NotSupportedException();
        //     }

        //     User user = new User()
        //     {
        //         Password = userDTO.Password,
        //         PhoneNumber = userDTO.PhoneNumber,
        //         FirstName = "John",
        //         LastName = "Doe",
        //         Email = "john.doe@example.com",
        //         IsEmailVerified = false,
        //         IsPhoneVerified = false,
        //         ProfileUrl = "https://picsum.photos/200/300",
        //         BirthDate = new DateTime(1990, 1, 1),
        //     };

        //     await _userService.SaveAsync(user);

        //     return Ok();
        // }
    }
}
