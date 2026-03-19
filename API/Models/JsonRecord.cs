namespace API.Models
{
    public class JsonRecord
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string Username { get; set; } = string.Empty;

        public string? ToolType { get; set; }

        public string? Input { get; set; }

        public string? Output { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}