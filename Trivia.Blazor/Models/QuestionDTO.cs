namespace Trivia.Blazor.Models
{
    public class QuestionDTO
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public string[] Options { get; set; } = [];
        public string Category { get; set; } = "General";
    }
}
