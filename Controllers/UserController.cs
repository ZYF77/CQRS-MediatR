using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Commands;
using WebApplication1.Queries;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IMediator mediator) : ControllerBase
    {

        [HttpPost]
        public async Task <ActionResult> Create(CreateUserCommand command)
        {
            var userId = await mediator.Send(command);
            return Ok(new {Id = userId});
        }

        [HttpGet]
        public async Task <IActionResult> GetUser()
        {
            return Ok(await mediator.Send(new GetUserQuery()));
        }
    }
}
