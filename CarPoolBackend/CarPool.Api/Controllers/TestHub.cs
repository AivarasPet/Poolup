using Carpool.Domain.Dto;
using CarPool.Api.SignalR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace CarPool.Api.Controllers
{
    [Route("api/test")]
    [ApiController]
    public class TestHub : ControllerBase
    {
        private readonly IHubContext<NotifyHub> _hubContext;

        public TestHub(IHubContext<NotifyHub> hubContext)
        {
            _hubContext = hubContext;
        }

        [HttpPost]
        public async Task<ActionResult> Send([FromQuery] string message, int userId)
        {
            await _hubContext.Clients
                .User(userId.ToString())
                .SendAsync("test-topic", message);

            return Ok();
        }
    }
}
