using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Qlabs.Models.Entity;
using Qlabs.Services.Interface;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Qlabs.Services.Implementation
{
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _configuration;

        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(Users user, int roleId)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var keyStr = jwtSettings["Key"] ?? "SuperSecretKeyThatIsAtLeast32BytesLong!";
            var issuer = jwtSettings["Issuer"] ?? "Qlabs-api";
            var audience = jwtSettings["Audience"] ?? "Qlabs-api-users";

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyStr));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var nowUtc = DateTime.UtcNow;
            var issuedAtUnix = new DateTimeOffset(nowUtc).ToUnixTimeSeconds();

            var claims = new List<Claim>
            {
                new Claim("UserId", user.UsersId.ToString()),
                new Claim("UserBioId", user.UserBioId.ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.UsersId.ToString()),
                new Claim("RoleId", roleId.ToString()),
                new Claim("TokenType", "auth"),
                new Claim(JwtRegisteredClaimNames.Iat, issuedAtUnix.ToString(), ClaimValueTypes.Integer64)
            };

            double expiryInMinutes = double.TryParse(jwtSettings["ExpiryInMinutes"], out var minutes) ? minutes : 60;

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: nowUtc.AddMinutes(expiryInMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
