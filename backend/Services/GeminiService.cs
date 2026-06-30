using System.Net.Http.Json;

namespace NippardCoach.Api.Services;

public interface IGeminiService
{
    Task<string> AskAsync(string question, string context, CancellationToken ct = default);
}

public class GeminiService : IGeminiService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public GeminiService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<string> AskAsync(string question, string context, CancellationToken ct = default)
    {
        var apiKey = _configuration["Gemini:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException(
                "Gemini:ApiKey ayarlanmamış. 'dotnet user-secrets set Gemini:ApiKey <key>' ile ekleyin.");
        }

        var model = _configuration["Gemini:Model"] ?? "gemini-2.5-flash";
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";

        var prompt = string.IsNullOrWhiteSpace(context)
            ? question
            : $"Aşağıdaki bilgi kaynaklarını referans alarak soruyu Türkçe yanıtla.\n\nKaynaklar:\n{context}\n\nSoru: {question}";

        var requestBody = new
        {
            contents = new[]
            {
                new { parts = new[] { new { text = prompt } } }
            }
        };

        using var response = await _httpClient.PostAsJsonAsync(url, requestBody, ct);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<GeminiResponse>(cancellationToken: ct);
        return result?.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text
               ?? "Yanıt alınamadı.";
    }

    private class GeminiResponse
    {
        public List<Candidate>? Candidates { get; set; }

        public class Candidate
        {
            public ContentPart? Content { get; set; }
        }

        public class ContentPart
        {
            public List<Part>? Parts { get; set; }
        }

        public class Part
        {
            public string? Text { get; set; }
        }
    }
}
