using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace SyntxStylizer;

public static class ApiClient
{
    static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(60) };

    public static async Task<(bool Ok, string Message)> TestConnectionAsync(AppSettings s)
    {
        var (ok, text) = await CompleteAsync(s, "Ответь одним словом: проверка");
        return ok ? (true, $"Подключение успешно. Ответ модели: {text}") : (false, text);
    }

    public static async Task<(bool Ok, string Text)> CompleteAsync(AppSettings s, string userMessage)
    {
        var url = s.BaseUrl.TrimEnd('/') + "/" + s.EndpointPath.TrimStart('/');
        var body = new
        {
            model = s.Model,
            temperature = s.Temperature,
            max_tokens = s.MaxTokens,
            messages = new[] { new { role = "user", content = userMessage } }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", s.ApiKey);

        try
        {
            using var response = await Http.SendAsync(request);
            var text = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return (false, $"HTTP {(int)response.StatusCode} {response.ReasonPhrase}\n{Shorten(text)}");

            using var doc = JsonDocument.Parse(text);
            var answer = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return (true, answer?.Trim() ?? "");
        }
        catch (Exception ex)
        {
            return (false, $"Ошибка подключения: {ex.Message}");
        }
    }

    static string Shorten(string text) => text.Length > 300 ? text[..300] + "…" : text;
}
