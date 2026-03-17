using System.Text.Json;

namespace API.Services
{
    public class StringifyService
    {
        public JsonElement ConvertStringToJson(string jsonString)
        {
            using var doc = JsonDocument.Parse(jsonString);
            return doc.RootElement.Clone();
        }

        public string FormatJson(JsonElement element)
        {
            return JsonSerializer.Serialize(element, new JsonSerializerOptions
            {
                WriteIndented = true
            });
        }
    }
}