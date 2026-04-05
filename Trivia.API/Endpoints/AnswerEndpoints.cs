using Trivia.API.Data;
using Trivia.API.Models;

namespace Trivia.API.Endpoints;

public static class AnswerEndpoints
{
    public static void MapAnswerEndpoints(this WebApplication app)
    {
        app.MapPost("/answer", async (AnswerRequest request, AppDbContext db) =>
        {
            var question = await db.Questions.FindAsync(request.QuestionId);

            if (question is null)
                return Results.NotFound("Question not found.");

            var isCorrect = question.CorrectIndex == request.SelectedIndex;
            var correctAnswer = question.Options[question.CorrectIndex];

            return Results.Ok(new AnswerResponse(isCorrect, correctAnswer));
        })
        .WithTags("Answers");
    }
}