namespace API.Models
{
    public class StringifyRecord
    {
        public int Id { get; set; }
        public required string Username { get; set; }
        public required string JsonInput { get; set; }
        public required string ConvertedString { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}