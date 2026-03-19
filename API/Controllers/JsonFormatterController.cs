using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.Json.Nodes;
using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JsonFormatterController : ControllerBase
    {
        private readonly AppDbContext _context;

        public JsonFormatterController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("format")]
        public IActionResult Format([FromBody] JsonRequest request)
        {
            try
            {
                var options = new JsonDocumentOptions
                {
                    AllowTrailingCommas = request.AllowTrailingCommas,
                    CommentHandling = JsonCommentHandling.Skip
                };

                using var doc = JsonDocument.Parse(request.Json, options);

                // Format JSON
                var formatted = JsonSerializer.Serialize(doc, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });

                return Ok(new { valid = true, formatted });
            }
            catch (JsonException ex)
            {
                return BadRequest(new { valid = false, error = ex.Message });
            }
        }

        [HttpPost("validate")]
        public IActionResult Validate([FromBody] JsonRequest request)
        {
            try
            {
                var options = new JsonDocumentOptions
                {
                    AllowTrailingCommas = request.AllowTrailingCommas,
                    CommentHandling = JsonCommentHandling.Skip
                };

                using var doc = JsonDocument.Parse(request.Json, options);

                var formatted = JsonSerializer.Serialize(doc, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });

                return Ok(new
                {
                    valid = true,
                    formatted,
                    stats = new
                    {
                        elementCount = CountElements(doc.RootElement),
                        size = request.Json.Length,
                        formattedSize = formatted.Length,
                        minifiedSize = JsonSerializer.Serialize(doc).Length,
                        savings = JsonSerializer.Serialize(doc).Length - formatted.Length,
                        savingsPercent = Math.Round(((double)(JsonSerializer.Serialize(doc).Length - formatted.Length) / JsonSerializer.Serialize(doc).Length) * 100, 2)
                    }
                });
            }
            catch (JsonException ex)
            {
                return BadRequest(new
                {
                    valid = false,
                    error = ex.Message,
                    line = ex.LineNumber >= 0 ? ex.LineNumber : null,
                    position = ex.BytePositionInLine >= 0 ? ex.BytePositionInLine : null
                });
            }
        }

        [HttpPost("save")]
        public async Task<IActionResult> Save([FromBody] SaveJsonRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username))
            {
                return BadRequest(new { message = "Username is required" });
            }

            if (string.IsNullOrWhiteSpace(request.Output))
            {
                return BadRequest(new { message = "Output is required" });
            }

            var record = new JsonRecord
            {
                Username = request.Username.Trim(),
                ToolType = "JsonFormatter",
                Input = request.Input ?? string.Empty,
                Output = request.Output,
                CreatedAt = DateTime.UtcNow
            };

            _context.JsonRecords.Add(record);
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

            var records = await _context.JsonRecords
                .Where(x => x.Username == username)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return Ok(records);
        }

        // Helper to count elements recursively
        private int CountElements(JsonElement element)
        {
            int count = 0;

            switch (element.ValueKind)
            {
                case JsonValueKind.Object:
                    foreach (var prop in element.EnumerateObject())
                    {
                        count += 1 + CountElements(prop.Value);
                    }
                    break;
                case JsonValueKind.Array:
                    foreach (var item in element.EnumerateArray())
                    {
                        count += 1 + CountElements(item);
                    }
                    break;
                default:
                    count = 1;
                    break;
            }

            return count;
        }
    }

    public class JsonRequest
    {
        public string Json { get; set; } = "";
        public int IndentSize { get; set; } = 2; // currently not used; default System.Text.Json indent is 2
        public bool AllowTrailingCommas { get; set; } = false;
    }

    public class SaveJsonRequest
    {
        public string Username { get; set; } = string.Empty;
        public string? Input { get; set; }
        public string Output { get; set; } = string.Empty;
    }
}