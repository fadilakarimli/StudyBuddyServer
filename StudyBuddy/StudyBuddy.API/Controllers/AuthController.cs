using MediatR;
using Microsoft.AspNetCore.Mvc;
using StudyBuddy.Application.Features.Users.Commands.ConfirmEmail;
using StudyBuddy.Application.Features.Users.Commands.LoginUser;
using StudyBuddy.Application.Features.Users.Commands.RegisterUser;

namespace StudyBuddy.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(new
            {
                result.UserId,
                result.FullName,
                result.Email,
                Message = "Qeydiyyat ugurla tamamlandi. Email tesdiq linki gonderildi."
            });
        }

        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromQuery] string email, [FromQuery] string token)
        {
            var isConfirmed = await _mediator.Send(new ConfirmEmailCommand
            {
                Email = email,
                Token = token
            });

            return Ok(new
            {
                Success = isConfirmed,
                Message = "Email ugurla tesdiq olundu."
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
