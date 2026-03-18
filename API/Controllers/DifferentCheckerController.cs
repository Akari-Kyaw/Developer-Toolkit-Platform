using API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DifferentCheckerController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DifferentCheckerController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("save")]
        public async Task<IActionResult> Save([FromBody] SaveDifferentCheckerRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username))
            {
                return BadRequest(new { message = "Username is required" });
            }

            if (string.IsNullOrWhiteSpace(request.Result))
            {
                return BadRequest(new { message = "Result is required" });
            }

            var record = new DifferentCheckerRecord
            {
                Username = request.Username.Trim(),
                InputA = request.InputA ?? string.Empty,
                InputB = request.InputB ?? string.Empty,
                Result = request.Result,
                CreatedAt = DateTime.UtcNow
            };

            _context.DifferentCheckerRecords.Add(record);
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

            var records = await _context.DifferentCheckerRecords
                .Where(x => x.Username == username)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return Ok(records);
        }
    }

    public class SaveDifferentCheckerRequest
    {
        public string Username { get; set; } = string.Empty;
        public string? InputA { get; set; }
        public string? InputB { get; set; }
        public string Result { get; set; } = string.Empty;
    }
}
