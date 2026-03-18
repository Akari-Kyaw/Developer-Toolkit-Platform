namespace API.Models
{
    public class DifferentCheckerRecord
    {
        public int Id { get; set; }
        public required string Username { get; set; }
        public required string InputA { get; set; }
        public required string InputB { get; set; }
        public required string Result { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
