using Carpool.Application.Interfaces;
using Carpool.Domain.Enum.Exceptions;
using Carpool.Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarPool.Api.Controllers
{
    [Route("messages")]
    [ApiController]
    [Authorize]
    public class MessagesController : ControllerBase
    {
        private readonly IMessageService _messageService;
        private readonly IUserTokenService _userTokenService;
        public MessagesController(IMessageService messageService, IUserTokenService userTokenService)
        {
            _messageService = messageService;
            _userTokenService = userTokenService;
        }

        [HttpPost]
        public async Task<ActionResult> SendMessage()
        {
            throw new CarException(CarExceptionType.UserHasNoAccessToThisCar);
            return Ok();
        } 
    }
}
