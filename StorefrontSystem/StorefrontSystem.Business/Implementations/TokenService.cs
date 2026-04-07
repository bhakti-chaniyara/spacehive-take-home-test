using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using StorefrontSystem.Business.Interfaces;
using StorefrontSystem.Entity;
using StorefrontSystem.Entity.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StorefrontSystem.Business.Implementations
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(AppUser user, string role)
        {
            var tokenSection = _configuration.GetSection("Token");
            var key = tokenSection.GetSection("Key").Value;
            var issuer = tokenSection.GetSection("Issuer").Value;
            var audience = tokenSection.GetSection("Audience").Value;
            var expireMinutes = Convert.ToInt32(tokenSection.GetSection("ExpireMinutes").Value);

            var tokenHandler = new JwtSecurityTokenHandler();
            var keyBytes = Encoding.UTF8.GetBytes(key ?? string.Empty);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] {
                    new Claim(ClaimTypes.Name, user.DisplayName),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, role)
                }),
                Expires = DateTime.UtcNow.AddMinutes(expireMinutes),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
