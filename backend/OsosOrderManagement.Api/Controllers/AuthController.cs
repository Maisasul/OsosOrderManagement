using MediatR;
using Microsoft.AspNetCore.Mvc;
using OsosOrderManagement.Application.Features.Auth.Commands.Register;
using OsosOrderManagement.Application.Features.Auth.Queries.Login;

namespace OsosOrderManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register(RegisterUserCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginUserQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
