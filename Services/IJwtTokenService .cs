using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MPAAPI.Services
{
    public interface IJwtTokenService { (string Token, DateTime ExpiresAt) Create(string username); }

    public class JwtTokenService(IConfiguration config) : IJwtTokenService
    {
        public (string Token, DateTime ExpiresAt) Create(string username)
        {
            var expires = DateTime.UtcNow.AddMinutes(15);
            var claims = new[] { new Claim(JwtRegisteredClaimNames.Sub, username), new Claim(ClaimTypes.Name, username), new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:SigningKey"]!));
            var jwt = new JwtSecurityToken(config["Jwt:Issuer"], config["Jwt:Audience"], claims, expires: expires, signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
            return (new JwtSecurityTokenHandler().WriteToken(jwt), expires);
        }
    }
}
