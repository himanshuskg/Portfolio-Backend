using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Portfolio.Api.Configurations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Portfolio.Api.Services.Implementation
{
    public class SecurityService
    {
        private readonly SecuritySettings _settings;

        public SecurityService(IOptions<SecuritySettings> options)
        {
            _settings = options.Value;
        }

        public bool VerifyHmacSignature(string payload, string receivedSignature)
        {
            if (string.IsNullOrEmpty(receivedSignature)) return false;

            var keyBytes = Encoding.UTF8.GetBytes(_settings.HmacSecret);
            var payloadBytes = Encoding.UTF8.GetBytes(payload);

            using var hmac = new HMACSHA256(keyBytes);
            var hash = hmac.ComputeHash(payloadBytes);
            var computedSignature = Convert.ToBase64String(hash);

            return CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(computedSignature),
                Encoding.UTF8.GetBytes(receivedSignature)
            );
        }
        public string GenerateJwtToken(string username)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.JwtKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("role", "admin"),
                new Claim("dev", "Himanshu")
            };

            var token = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                expires: DateTime.Now.AddDays(7), // Token valid for 1 week
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        public string GenerateOtp()
        {
            // Generates a cryptographically strong 6-digit random number
            return RandomNumberGenerator.GetInt32(100000, 999999).ToString();
        }
    }
}
