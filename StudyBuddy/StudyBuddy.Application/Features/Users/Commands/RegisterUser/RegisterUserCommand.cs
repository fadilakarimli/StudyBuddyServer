using MediatR;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Features.Users.Commands.RegisterUser
{
    public class RegisterUserCommand : IRequest<AuthUserDto>
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
