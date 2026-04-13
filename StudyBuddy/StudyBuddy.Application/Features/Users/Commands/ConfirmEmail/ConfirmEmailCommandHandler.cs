using MediatR;
using StudyBuddy.Application.Interfaces;

namespace StudyBuddy.Application.Features.Users.Commands.ConfirmEmail
{
    public class ConfirmEmailCommandHandler : IRequestHandler<ConfirmEmailCommand, bool>
    {
        private readonly IUserRepository _userRepository;

        public ConfirmEmailCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<bool> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email.Trim().ToLowerInvariant());
            if (user is null)
            {
                throw new Exception("Istifadeci tapilmadi");
            }

            if (user.IsEmailConfirmed)
            {
                return true;
            }

            if (string.IsNullOrWhiteSpace(user.EmailConfirmationToken) ||
                !string.Equals(user.EmailConfirmationToken, request.Token, StringComparison.Ordinal) ||
                !user.EmailConfirmationTokenExpiresAt.HasValue ||
                user.EmailConfirmationTokenExpiresAt.Value < DateTime.UtcNow)
            {
                throw new Exception("Tesdiq tokeni yalnisdir ve ya vaxti bitib");
            }

            user.IsEmailConfirmed = true;
            user.EmailConfirmationToken = null;
            user.EmailConfirmationTokenExpiresAt = null;

            await _userRepository.UpdateAsync(user);
            return true;
        }
    }
}
