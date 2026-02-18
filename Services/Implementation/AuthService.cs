using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Portfolio.Api.Data;
using Portfolio.Api.Models;
using Portfolio.Api.Services.Abstractions;
using Portfolio.Api.Services.Interfaces;

namespace Portfolio.Api.Services.Implementation
{
    public class AuthService : UserCredentialBase, IAuthService
    {
        private readonly AppDbContext _context;
        private readonly SecurityService _security;
        private readonly IMemoryCache _cache;
        private readonly MailService _mail;
        private readonly PasswordHasher<User> _hasher;

        public AuthService(AppDbContext context, SecurityService security, IMemoryCache cache, MailService mail)
        {
            _context = context;
            _security = security;
            _cache = cache;
            _mail = mail;
            _hasher = new PasswordHasher<User>();
        }

        // STAGE 1: Using the private helper to verify credentials
        public async Task<bool> InitiateLoginAsync(string username, string password, string receivedSignature)
        {
            // 1. Technical Handshake first
            string payload = $"{username}{password}";
            if (!_security.VerifyHmacSignature(payload, receivedSignature)) return false;

            // 2. Use our Private Helper for DB/Hash check
            var user = await GetVerifiedUserAsync(username, password);
            if (user == null) return false;

            // 3. Flow Logic
            string otp = _security.GenerateOtp();
            _cache.Set($"OTP_{username}", otp, TimeSpan.FromMinutes(5));
            await _mail.SendOtpEmailAsync(otp);

            return true;
        }

        // CHANGE PASSWORD: Also uses the private helper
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
            if (_cache.TryGetValue(cacheKey, out string? cachedOtp) && cachedOtp == userOtp)
            {
                _cache.Remove(cacheKey);
                return _security.GenerateJwtToken(username);
            }
            return null;
        }

        // --- PRIVATE HELPER (The "DRY" logic) ---
        private async Task<User?> GetVerifiedUserAsync(string username, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null) return null;

            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);

            return result == PasswordVerificationResult.Success ? user : null;
        }
    }
}