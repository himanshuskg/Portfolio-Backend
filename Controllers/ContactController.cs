using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Portfolio.Api.Data;

namespace Portfolio.Api.Controllers
{
    [ApiController]
    [Route("api/interactions")]
    public class ContactController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ContactController(AppDbContext context)
        {
            _context = context;
        }

        [AllowAnonymous]
        [EnableRateLimiting("fixed")]
        [HttpPost("contact")]
        public async Task<IActionResult> SendContact([FromBody] ContactMessage message)
        {
            // Turnstile check will go here next
            _context.ContactMessages.Add(message);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Message received safely." });
        }

        [AllowAnonymous]
        [EnableRateLimiting("fixed")]
        [HttpPost("feedback")]
        public async Task<IActionResult> LeaveFeedback([FromBody] Feedback feedback)
        {
            // Turnstile check will go here next
            _context.Feedbacks.Add(feedback);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Thanks for the feedback!" });
        }

        
        [Authorize(Roles = "Admin")]
        [HttpGet("messages")]
        public async Task<IActionResult> GetMessages()
        {
            var data = await _context.ContactMessages.OrderByDescending(x => x.SentAt).ToListAsync();
            return Ok(data);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("feedbacks")]
        public async Task<IActionResult> GetFeedbacks()
        {
            var data = await _context.Feedbacks.OrderByDescending(x => x.CreatedAt).ToListAsync();
            return Ok(data);
        }
    }
}