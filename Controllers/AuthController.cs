using Microsoft.AspNetCore.Mvc;
using Portfolio.Api.Services.Interfaces;

namespace Portfolio.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromHeader(Name = "X-HMAC-Signature")] string signature,[FromBody] LoginRequest request)
        {
            // The service handles HMAC, DB verification, OTP generation, and Email sending.
            var success = await _auth.InitiateLoginAsync(request.Username, request.Password, signature);

            if (!success)
                return Unauthorized(new { message = "Authentication failed. Check credentials or handshake." });

            return Ok(new { message = "Credentials verified. OTP has been sent to your email." });
        }

        [HttpPost("verify")]
        public async Task<IActionResult> Verify([FromBody] VerifyRequest request)
        {
            // The service checks the cache for the OTP and returns a JWT if valid.
            var token = await _auth.CompleteLoginAsync(request.Username, request.Otp);

            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { message = "Invalid or expired OTP." });

            return Ok(new { token });
        }

        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            var success = await _auth.ChangePasswordAsync(request.Username, request.OldPassword, request.NewPassword);

            if (!success)
                return BadRequest(new { message = "Could not change password. Verify your current password." });

            return Ok(new { message = "Password updated successfully." });
        }
    }

    // (DTOs)
    public record LoginRequest(string Username, string Password);
    public record VerifyRequest(string Username, string Otp);
    public record ChangePasswordRequest(string Username, string OldPassword, string NewPassword);
}