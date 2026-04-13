using MediatR;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Features.Users.Commands.LoginUser
{
    public class LoginUserCommand : IRequest<AuthUserDto>
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
