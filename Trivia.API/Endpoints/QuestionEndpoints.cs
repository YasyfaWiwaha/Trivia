using Microsoft.EntityFrameworkCore;
using Trivia.API.Data;
using Trivia.API.Models;
namespace Trivia.API.Endpoints;

public static class QuestionEndpoints
{
    public static void MapQuestionEndpoints(this WebApplication app)
    {
        app.MapGet("/question", async (AppDbContext db) =>
        {
            var question = await db.Questions
                .OrderBy(q => EF.Functions.Random())
                .FirstOrDefaultAsync();

            if (question is null)
                return Results.NotFound("No questions found.");

            var dto = new QuestionDTO
            {
                Id = question.Id,
                Text = question.Text,
                Options = question.Options,
                Category = question.Category
            };

            return Results.Ok(dto);
        })
        .WithTags("Questions");
    }
}