using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using API.Models;
using API.Repositories;
using API.Services;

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
public async Task<IActionResult> Convert([FromBody] JsonElement payload)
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

    // ✅ Format JSON here
    var formattedJson = _service.FormatJson(converted);

    var record = new StringifyRecord
    {
        JsonInput = inputJson,
        ConvertedString = formattedJson,
        CreatedAt = DateTime.Now
    };

    await _repository.AddAsync(record);

    return Ok(formattedJson);
}

        [HttpGet("history")]
        public async Task<IActionResult> GetHistory()
        {
            var data = await _repository.GetAllAsync();
            return Ok(data);
        }
    }
}