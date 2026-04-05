using Trivia.API.Models;

namespace Trivia.API.Data;

public static class DbInitializer
{
    public static void InitializeData(AppDbContext db)
    {
        if (db.Questions.Any()) return;

        db.Questions.AddRange(
            new Question
            {
                Text = "Which movie features the fictional mineral 'Unobtanium' as a key plot element?",
                Options = ["Dune", "Interstellar", "Avatar", "The Matrix"],
                CorrectIndex = 2,
                Category = "Pop Culture"
            },
            new Question
            {
                Text = "What is the only planet in our solar system that rotates on its side?",
                Options = ["Uranus", "Neptune", "Saturn", "Mars"],
                CorrectIndex = 0,
                Category = "Science"
            },
            new Question
            {
                Text = "Which historical figure is believed to have died from a monkey bite infection?",
                Options = ["Julius Caesar", "Napoleon Bonaparte", "Genghis Khan", "Alexander the Great"],
                CorrectIndex = 3,
                Category = "History"
            },
            new Question
            {
                Text = "In the TV show 'Breaking Bad', what is Walter White’s alias?",
                Options = ["Schrödinger", "Heisenberg", "Hawking", "Eisenhower"],
                CorrectIndex = 1,
                Category = "Pop Culture"
            },
            new Question
            {
                Text = "What is the scientific term for the 'fear of long words' (ironically)?",
                Options = ["Logophobia", "Sesquipedalophobia", "Lexicophobia", "Hippopotomonstrosesquipedaliophobia"],
                CorrectIndex = 3,
                Category = "Science"
            },
            new Question
            {
                Text = "Which ancient civilization built Machu Picchu?",
                Options = ["Maya", "Aztec", "Inca", "Olmec"],
                CorrectIndex = 2,
                Category = "History"
            },
            new Question
            {
                Text = "What was the first video game to feature Mario?",
                Options = ["Super Mario Bros.", "Mario Kart", "Donkey Kong", "Mario Bros."],
                CorrectIndex = 2,
                Category = "Pop Culture"
            },
            new Question
            {
                Text = "What element has the chemical symbol 'W'?",
                Options = ["Titanium", "Tungsten", "Tantalum", "Tellurium"],
                CorrectIndex = 1,
                Category = "Science"
            },
            new Question
            {
                Text = "Which war was sparked by the assassination of Archduke Franz Ferdinand?",
                Options = ["The Cold War", "World War II", "World War I", "The Crimean War"],
                CorrectIndex = 2,
                Category = "History"
            },
            new Question
            {
                Text = "Which band released the album 'Dark Side of the Moon'?",
                Options = ["Queen", "The Beatles", "Pink Floyd", "Led Zeppelin"],
                CorrectIndex = 2,
                Category = "Pop Culture"
            }
        );

        db.SaveChanges();
    }
}
