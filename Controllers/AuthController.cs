using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Portfolio.Api.Services;

namespace Portfolio.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly SecurityService _security;
        private readonly MailService _mail;
        private readonly IMemoryCache _cache;

        public AuthController(SecurityService security, MailService mail, IMemoryCache cache)
        {
            _security = security;
            _mail = mail;
            _cache = cache;
        }

        // STAGE 1: The Challenge
        // React sends an HMAC signature of the word "login" + timestamp
        [HttpPost("challenge")]
        public async Task<IActionResult> Login([FromHeader(Name = "X-HMAC-Signature")] string signature, [FromBody] string payload)
        {
            // 1. Verify HMAC (Is it really my React app?)
            if (!_security.VerifyHmacSignature(payload, signature))
                return Unauthorized("Invalid HMAC Handshake");

            // 2. Generate and Cache OTP (valid for 5 minutes)
            string otp = _security.GenerateOtp();
            _cache.Set("AdminOTP", otp, TimeSpan.FromMinutes(5));

            // 3. Send via mail
            await _mail.SendOtpEmailAsync(otp);

            return Ok(new { message = "OTP sent to your professional mail." });
        }

        // STAGE 2: Verification
        [HttpPost("verify")]
        public IActionResult Verify([FromBody] string userOtp)
        {
            if (_cache.TryGetValue("AdminOTP", out string? cachedOtp) && cachedOtp == userOtp)
            {
                _cache.Remove("AdminOTP"); // Clear OTP after use

                string token = _security.GenerateJwtToken("HimanshuSahu");
                return Ok(new { token });
            }

            return Unauthorized("Invalid or expired OTP.");
        }
    }
}
