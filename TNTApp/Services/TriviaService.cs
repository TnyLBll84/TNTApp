using System.Net.Http.Json;
using System.Text.Json.Serialization;
using TNTApp.Models;

namespace TNTApp.Services;

public class TriviaService : ITriviaService
{
    private readonly HttpClient _http = new();

    public string BuildUrl(int amount, int? category, string? difficulty, string? type)
    {
        // OpenTDB format
        // Example: https://opentdb.com/api.php?amount=10&category=9&difficulty=easy&type=multiple
        var parts = new List<string>
        {
            $"amount={amount}"
        };

        if (category.HasValue && category.Value > 0)
            parts.Add($"category={category.Value}");

        if (!string.IsNullOrWhiteSpace(difficulty))
            parts.Add($"difficulty={difficulty}");

        if (!string.IsNullOrWhiteSpace(type))
            parts.Add($"type={type}");

        return $"https://opentdb.com/api.php?{string.Join("&", parts)}";
    }

    public async Task<List<QuestionModel>> GetQuestionsAsync(
        int amount,
        int? category,
        string? difficulty,
        string? type,
        CancellationToken ct = default)
    {
        var url = BuildUrl(amount, category, difficulty, type);

        var dto = await _http.GetFromJsonAsync<OpenTdbResponse>(url, cancellationToken: ct);

        var results = new List<QuestionModel>();

        if (dto?.Results == null)
            return results;

        foreach (var q in dto.Results)
        {
            // Decode HTML entities from OpenTDB
            var question = System.Net.WebUtility.HtmlDecode(q.Question);
            var correct = System.Net.WebUtility.HtmlDecode(q.CorrectAnswer);
            var incorrect = q.IncorrectAnswers?.Select(System.Net.WebUtility.HtmlDecode).ToList() ?? new();

            results.Add(new QuestionModel
            {
                Question = question,
                CorrectAnswer = correct,
                IncorrectAnswers = incorrect
            });
        }

        return results;
    }

    // --- DTOs for OpenTDB ---
    private sealed class OpenTdbResponse
    {
        [JsonPropertyName("response_code")]
        public int ResponseCode { get; set; }

        [JsonPropertyName("results")]
        public List<OpenTdbQuestion>? Results { get; set; }
    }

    private sealed class OpenTdbQuestion
    {
        [JsonPropertyName("question")]
        public string Question { get; set; } = "";

        [JsonPropertyName("correct_answer")]
        public string CorrectAnswer { get; set; } = "";

        [JsonPropertyName("incorrect_answers")]
        public List<string> IncorrectAnswers { get; set; } = new();
    }
}
