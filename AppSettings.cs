using System.IO;
using System.Text.Json;

namespace SyntxStylizer;

public class AppSettings
{
    public string BaseUrl { get; set; } = "https://ask.chadgpt.ru/api/v1";
    public string EndpointPath { get; set; } = "/chat/completions";
    public string Model { get; set; } = "gpt-6.1-terra";
    public string ApiKey { get; set; } = "";
    public double Temperature { get; set; } = 0.2;
    public int MaxTokens { get; set; } = 2560;
    public int FontSize { get; set; } = 24;

    public static string FilePath => Path.Combine(AppContext.BaseDirectory, "settings.json");

    public static AppSettings Load()
    {
        if (!File.Exists(FilePath))
            return new AppSettings();
        return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new AppSettings();
    }

    public void Save()
    {
        var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(FilePath, json);
    }
}
