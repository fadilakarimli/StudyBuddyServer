using MediatR;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Application.Interfaces;

namespace StudyBuddy.Application.Features.Users.Commands.LoginUser
{
    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, AuthUserDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtTokenService _jwtTokenService;

        public LoginUserCommandHandler(IUserRepository userRepository, IJwtTokenService jwtTokenService)
        {
            _userRepository = userRepository;
            _jwtTokenService = jwtTokenService;
        }

        public async Task<AuthUserDto> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email.Trim().ToLowerInvariant())
                ?? throw new Exception("Email ve ya sifre sehvdir");

            var isValidPassword = BCrypt.Net.BCrypt.Verify(request.Password, user.Password);
            if (!isValidPassword)
            {
                throw new Exception("Email ve ya sifre sehvdir");
            }

            if (!user.IsEmailConfirmed)
            {
                throw new Exception("Email tesdiqlenmeyib. Zehmet olmasa emaili tesdiq edin.");
            }

            return new AuthUserDto
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Token = _jwtTokenService.GenerateToken(user)
            };
        }
    }
}
