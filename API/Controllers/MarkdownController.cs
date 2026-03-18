using API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MarkdownController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MarkdownController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("save")]
        public async Task<IActionResult> Save([FromBody] SaveMarkdownRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username))
            {
                return BadRequest(new { message = "Username is required" });
            }

            if (string.IsNullOrWhiteSpace(request.HtmlOutput))
            {
                return BadRequest(new { message = "HTML output is required" });
            }

            var record = new MarkdownRecord
            {
                Username = request.Username.Trim(),
                MarkdownInput = request.MarkdownInput ?? string.Empty,
                HtmlOutput = request.HtmlOutput,
                CreatedAt = DateTime.UtcNow
            };

            _context.MarkdownRecords.Add(record);
            await _context.SaveChangesAsync();

            return Ok(record);
        }

        [HttpGet("history/{username}")]
        public async Task<IActionResult> GetHistory(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return BadRequest(new { message = "Username is required" });
            }

            var records = await _context.MarkdownRecords
                .Where(x => x.Username == username)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return Ok(records);
        }
    }

    public class SaveMarkdownRequest
    {
        public string Username { get; set; } = string.Empty;
        public string? MarkdownInput { get; set; }
        public string HtmlOutput { get; set; } = string.Empty;
    }
}
