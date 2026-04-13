using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using StudyBuddy.Application.Interfaces;
using StudyBuddy.Domain.Entities;

namespace StudyBuddy.API.Services
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly IConfiguration _configuration;

        public JwtTokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(User user)
        {
            var issuer = _configuration["Jwt:Issuer"] ?? throw new Exception("Jwt:Issuer config yoxdur");
            var audience = _configuration["Jwt:Audience"] ?? throw new Exception("Jwt:Audience config yoxdur");
            var key = _configuration["Jwt:Key"] ?? throw new Exception("Jwt:Key config yoxdur");
            var expiresMinutes = int.TryParse(_configuration["Jwt:ExpiresInMinutes"], out var parsedMinutes) ? parsedMinutes : 60;

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.Email, user.Email),
                new("name", user.FullName),
                new("userId", user.Id.ToString())
            };

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiresMinutes),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
