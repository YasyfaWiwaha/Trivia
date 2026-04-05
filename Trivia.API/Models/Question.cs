namespace Trivia.API.Models
{
    public class Question
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public string[] Options { get; set; } = [];
        public int CorrectIndex { get; set; }
        public string Category { get; set; } = "General";
    }
}
