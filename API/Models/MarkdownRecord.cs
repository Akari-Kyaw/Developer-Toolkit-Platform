namespace API.Models
{
    public class MarkdownRecord
    {
        public int Id { get; set; }
        public required string Username { get; set; }
        public required string MarkdownInput { get; set; }
        public required string HtmlOutput { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
