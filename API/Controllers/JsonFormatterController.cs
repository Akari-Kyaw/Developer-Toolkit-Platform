using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JsonFormatterController : ControllerBase
    {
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
}