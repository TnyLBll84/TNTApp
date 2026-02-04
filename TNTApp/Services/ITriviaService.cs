using TNTApp.Models;

namespace TNTApp.Services;

public interface ITriviaService
{
    string BuildUrl(int amount, int? category, string? difficulty, string? type);

    Task<List<QuestionModel>> GetQuestionsAsync(
        int amount,
        int? category,
        string? difficulty,
        string? type,
        CancellationToken ct = default);
}
