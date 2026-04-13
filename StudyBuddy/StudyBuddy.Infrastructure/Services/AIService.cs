using Microsoft.Extensions.Configuration;
using StudyBuddy.Application.Interfaces;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

public class AIService : IAIService
{
    private const string OpenRouterUrl = "https://openrouter.ai/api/v1/chat/completions";

    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _referer;
    private readonly string _appName;

    public AIService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;

        _apiKey = (config["OpenRouter:ApiKey"] ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            throw new Exception("OpenRouter:ApiKey tapilmadi");
        }

        _referer = (config["Application:BaseUrl"] ?? "https://localhost:7275").Trim();
        _appName = (config["OpenRouter:AppName"] ?? "StudyBuddy.API").Trim();
    }

    public async Task<string> GenerateLesson(string topic, string level)
    {
        var prompt = $@"
Explain {topic} in {level} level.
Make it simple, structured and readable.
Use headings and bullet points.";

        return await SendRequest(prompt);
    }

    public async Task<string> GenerateQuiz(string topic, string level, int questionCount, string? userRequest = null)
    {
        var count = Math.Clamp(questionCount, 1, 30);

        var prompt = $@"
You are a quiz generator.

Create exactly {count} multiple choice questions about '{topic}' for '{level}' level.

Rules:
1. Return ONLY valid JSON array.
2. Do NOT use markdown.
3. Do NOT add explanation text.
4. Each item must be:
{{
  ""question"": ""string"",
  ""options"": [""string"", ""string"", ""string"", ""string""],
  ""correctAnswer"": ""one of the options exactly""
}}

User request: {userRequest ?? "none"}

Output example:
[
  {{
    ""question"": ""..."",
    ""options"": [""A"", ""B"", ""C"", ""D""],
    ""correctAnswer"": ""A""
  }}
]";

        return await SendRequest(prompt);
    }

    public async Task<string> GenerateChatResponse(string message)
    {
        var prompt = $@"
You are a study assistant.
Reply clearly and briefly to the user's message.
If the user asks for a quiz, answer in a way that helps generate or start a quiz.
User message: {message}";

        return await SendRequest(prompt);
    }

    private async Task<string> SendRequest(string prompt)
    {
        var body = new
        {
            model = "openai/gpt-4o-mini",
            messages = new[]
            {
                new { role = "user", content = prompt }
            }
        };

        var request = new HttpRequestMessage(HttpMethod.Post, OpenRouterUrl)
        {
            Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
        };

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        request.Headers.TryAddWithoutValidation("HTTP-Referer", _referer);
        request.Headers.TryAddWithoutValidation("X-Title", _appName);

        var response = await _httpClient.SendAsync(request);
        var responseString = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            if ((int)response.StatusCode == 401)
            {
                throw new Exception("AI request failed: 401 - OpenRouter acariniz yanlisdir, vaxti bitib ve ya deaktiv edilib. OpenRouter ApiKey-i yenileyin.");
            }

            throw new Exception($"AI request failed: {(int)response.StatusCode} - {responseString}");
        }

        using var doc = JsonDocument.Parse(responseString);

        return doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? string.Empty;
    }
}
