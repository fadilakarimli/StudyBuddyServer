using MediatR;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Application.Interfaces;
using StudyBuddy.Domain.Entities;

namespace StudyBuddy.Application.Features.Users.Commands.RegisterUser
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, AuthUserDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;

        public RegisterUserCommandHandler(IUserRepository userRepository, IEmailService emailService)
        {
            _userRepository = userRepository;
            _emailService = emailService;
        }

        public async Task<AuthUserDto> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var normalizedEmail = request.Email.Trim().ToLowerInvariant();

            var existing = await _userRepository.GetByEmailAsync(normalizedEmail);
            if (existing != null)
            {
                throw new Exception("Bu email ile qeydiyyat var");
            }

            var emailConfirmationToken = Guid.NewGuid().ToString("N");

            var user = new User
            {
                FullName = request.FullName.Trim(),
                Email = normalizedEmail,
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
                IsEmailConfirmed = false,
                EmailConfirmationToken = emailConfirmationToken,
                EmailConfirmationTokenExpiresAt = DateTime.UtcNow.AddHours(24)
            };

            await _userRepository.AddAsync(user);
            await _emailService.SendEmailConfirmationAsync(user.Email, user.FullName, emailConfirmationToken);

            return new AuthUserDto
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Token = string.Empty
            };
        }
    }
}
