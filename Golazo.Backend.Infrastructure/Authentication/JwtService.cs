using Golazo.Backend.Application.Interfaces;
using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace Golazo.Backend.Infrastructure.Authentication
{
    public class JwtService : IJwtService
    {
        private readonly JwtSettings _jwtSettings;
        private readonly UserManager<AppUser> _userManager;
        private readonly IConfiguration _configuration;

        public JwtService(IOptions<JwtSettings> jwtSettings, UserManager<AppUser> userManager, IConfiguration configuration)
        {
            _jwtSettings = jwtSettings.Value;
            _userManager = userManager;
            _configuration = configuration;
        }
        public string GenerateAuthToken(User domainUser)
        {
            var user = _userManager.FindByIdAsync(domainUser.Id.ToString()).Result
                ?? throw new InvalidOperationException($"User {domainUser.Id} not found.");
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name,user.UserName!),
                new(ClaimTypes.Email, user.Email ?? string.Empty),
                new Claim("SecurityStamp", user.SecurityStamp ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),

            };

            var userRoles = _userManager.GetRolesAsync(user).Result;
            foreach (var role in userRoles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            int tokenValidityDays = _configuration.GetValue<int>("Tokens:AuthTokenDays");

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.ValidIssuer,
                audience: _jwtSettings.ValidAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(tokenValidityDays),
                signingCredentials: credentials
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return tokenString;
        }

        public string GenerateOtpToken(string email, string otp)
        {
            var claims = new List<Claim>
            {
                new Claim("email", email),
                new Claim("otp", otp)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
              issuer: _jwtSettings.ValidIssuer,
              audience: _jwtSettings.ValidAudience,
              claims: claims,
              expires: DateTime.UtcNow.AddMinutes(10),
              signingCredentials: credentials
            );
            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return tokenString;
        }

        public string GeneratePasswordResetToken(string email)
        {
            var claims = new List<Claim>
            {
                new Claim("email", email),
                new Claim("type", "PasswordReset")
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
              issuer: _jwtSettings.ValidIssuer,
              audience: _jwtSettings.ValidAudience,
              claims: claims,
              expires: DateTime.UtcNow.AddMinutes(10),
              signingCredentials: credentials
            );
            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return tokenString;
        }

        public T ValidateToken<T>(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_jwtSettings.SecretKey);
            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = _jwtSettings.ValidIssuer,
                ValidateAudience = true,
                ValidAudience = _jwtSettings.ValidAudience,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);
            var jwtToken = (JwtSecurityToken)validatedToken;

            return JsonSerializer.Deserialize<T>(
                jwtToken.Payload.SerializeToJson(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            ) ?? throw new ArgumentException("Invalid or expired token.");
        }
    }
}
