using StudyBuddy.Domain.Entities;

namespace StudyBuddy.Application.Interfaces
{
    public interface IJwtTokenService
    {
        string GenerateToken(User user);
    }
}
