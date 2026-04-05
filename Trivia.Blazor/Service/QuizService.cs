using System.Net.Http.Json;
using Trivia.Blazor.Models;

namespace Trivia.Blazor.Service;

public class QuizService
{
    private readonly HttpClient _httpClient;

    public QuizService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<QuestionDTO?> GetQuestionAsync()
    {
        return await _httpClient.GetFromJsonAsync<QuestionDTO>("/question");
    }

    public async Task<AnswerResponse?> SubmitAnswerAsync(int questionId, int selectedIndex)
    {
        var request = new AnswerRequest(questionId, selectedIndex);
        var response = await _httpClient.PostAsJsonAsync("/answer", request);
        return await response.Content.ReadFromJsonAsync<AnswerResponse>();
    }
}