using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using API.Models;
using API.Repositories;
using API.Services;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StringifyController : ControllerBase
    {
        private readonly IStringifyRecordRepository _repository;
        private readonly StringifyService _service;

        public StringifyController(IStringifyRecordRepository repository, StringifyService service)
        {
            _repository = repository;
            _service = service;
        }

        [HttpPost("convert")]
        public IActionResult Convert([FromBody] JsonElement payload)
        {
            string inputJson;
            JsonElement converted;

            if (payload.ValueKind == JsonValueKind.Object &&
                payload.TryGetProperty("body", out var bodyValue) &&
                bodyValue.ValueKind == JsonValueKind.String)
            {
                inputJson = bodyValue.GetString()!;
                converted = _service.ConvertStringToJson(inputJson);
            }
            else
            {
                inputJson = payload.GetRawText();
                converted = payload;
            }

            var formattedJson = _service.FormatJson(converted);
            return Ok(formattedJson);
        }

        [HttpPost("save")]
        public async Task<IActionResult> Save([FromBody] SaveStringifyRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username))
            {
                return BadRequest(new { message = "Username is required" });
            }

            if (string.IsNullOrWhiteSpace(request.ConvertedString))
            {
                return BadRequest(new { message = "Converted result is required" });
            }

            var record = new StringifyRecord
            {
                Username = request.Username.Trim(),
                JsonInput = request.JsonInput ?? string.Empty,
                ConvertedString = request.ConvertedString,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(record);
            return Ok(record);
        }

        [HttpGet("history/{username}")]
        public async Task<IActionResult> GetHistory(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return BadRequest(new { message = "Username is required" });
            }

            var data = await _repository.GetByUsernameAsync(username.Trim());
            return Ok(data);
        }
    }

    public class SaveStringifyRequest
    {
        public string Username { get; set; } = string.Empty;
        public string? JsonInput { get; set; }
        public string ConvertedString { get; set; } = string.Empty;
    }
}