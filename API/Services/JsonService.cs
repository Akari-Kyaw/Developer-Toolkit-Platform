using System.Text.Json;

public class JsonService
{
    public (bool IsValid, string Result) FormatJson(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            var formatted = JsonSerializer.Serialize(doc.RootElement, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            return (true, formatted);
        }
        catch (JsonException ex)
        {
            return (false, ex.Message);
        }
    }
}