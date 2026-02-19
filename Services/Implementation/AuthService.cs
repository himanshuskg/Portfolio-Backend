using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Portfolio.Api.Configurations;
using Portfolio.Api.Data;
using Portfolio.Api.Handlers;
using Portfolio.Api.Models;
using Portfolio.Api.Services.Abstractions;
using Portfolio.Api.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Portfolio.Api.Services.Implementation
{
    public class AuthService : UserCredentialBase, IAuthService
    {
        private readonly AppDbContext _context;
        private readonly SecuritySettings _securitySettings;
        private readonly IMemoryCache _cache;
        private readonly MailService _mail;
        private readonly PasswordHasher<User> _hasher;

        public AuthService(AppDbContext context, IMemoryCache cache, MailService mail, IOptions<SecuritySettings> options)
        {
            _context = context;
            _cache = cache;
            _mail = mail;
            _hasher = new PasswordHasher<User>();
            _securitySettings = options.Value;
        }

        public async Task<bool> InitiateLoginAsync(string username, string password)
        {
            string attemptKey = $"pwd_attempts_{username}";
            string lockKey = $"pwd_lock_{username}";

            // 10 Check if account is locked
            if (_cache.TryGetValue(lockKey, out _))
                throw new AccountLockedException("Too many failed login attempts.");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

            bool passwordValid = false;

            if (user != null)
            {
                var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
                passwordValid = result == PasswordVerificationResult.Success;
            }

            if (passwordValid)
            {
                _cache.Remove(attemptKey);// Reset attempts on success
                string otp = GenerateOtp();
                _cache.Set($"OTP_{username}", otp, TimeSpan.FromMinutes(5));
                await _mail.SendOtpEmailAsync(otp);

                return true;
            }
            else
            {
                // Increment attempts EVEN IF user not found
                int attempts = _cache.Get<int?>(attemptKey) ?? 0;
                attempts++;

                if (attempts >= 5)
                {
                    _cache.Set(lockKey, true, TimeSpan.FromMinutes(10));
                    _cache.Remove(attemptKey);

                    throw new AccountLockedException("Too many failed login attempts.");
                }

                _cache.Set(attemptKey, attempts, TimeSpan.FromMinutes(10));

                return false;
            }
        }

        public async Task<bool> ChangePasswordAsync(string username, string oldPassword, string newPassword)
        {
            var user = await GetVerifiedUserAsync(username, password: oldPassword);
            if (user == null) return false;

            string newHash = _hasher.HashPassword(user, newPassword);
            await UpdateStoredHashAsync(_context, user.Id, newHash);
            return true;
        }

        public async Task<string?> CompleteLoginAsync(string username, string userOtp)
        {
            string cacheKey = $"OTP_{username}";
            string attemptKey = $"otp_attempts_{username}";
            string lockKey = $"otp_lock_{username}";

            // Check if user is locked out (10-minute penalty)
            if (_cache.TryGetValue(lockKey, out _))
            {
                throw new AccountLockedException("Too many failed OTP attempts. Account locked for 10 minutes.");
            }

            // Get current OTP from cache
            if (!_cache.TryGetValue(cacheKey, out string? cachedOtp))
            {
                return null; // OTP expired or never generated
            }
            
            if (cachedOtp == userOtp)// Verify OTP logic
            {
                _cache.Remove(cacheKey);// Success: Clear OTP and Attempts
                _cache.Remove(attemptKey);
                return GenerateJwtToken(username);
            }
            else
            {
                
                int attempts = _cache.Get<int?>(attemptKey) ?? 0;// Failure: Increment Attempts
                attempts++;

                if (attempts >= 5)
                {
                    _cache.Set(lockKey, true, TimeSpan.FromMinutes(10));// Lock for 10 minutes
                    _cache.Remove(attemptKey);
                    _cache.Remove(cacheKey); // Optional: kill the OTP on lockout
                }
                else
                {
                    _cache.Set(attemptKey, attempts, TimeSpan.FromMinutes(5));// Update attempts (valid for 5 mins)
                }
                return null;
            }
        }

        #region Private Methods
        private async Task<User?> GetVerifiedUserAsync(string username, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null) return null;

            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);

            return result == PasswordVerificationResult.Success ? user : null;
        }

        private string GenerateJwtToken(string username)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_securitySettings.JwtKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Role, "Admin"),
                new Claim("dev", "Himanshu")
            };

            var token = new JwtSecurityToken(
                issuer: _securitySettings.Issuer,
                audience: _securitySettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1), 
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        private string GenerateOtp()
        {
            return RandomNumberGenerator.GetInt32(100000, 999999).ToString();
        }
        #endregion
    }
}