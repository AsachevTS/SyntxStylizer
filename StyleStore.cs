using System.IO;
using System.Text.Json;

namespace SyntxStylizer;

public class StyleItem
{
    public string Name { get; set; } = "";
    public string Prompt { get; set; } = "";
}

public static class StyleStore
{
    public static string FilePath => Path.Combine(AppContext.BaseDirectory, "styles.json");

    public static List<StyleItem> Load()
    {
        if (File.Exists(FilePath))
        {
            var items = JsonSerializer.Deserialize<List<StyleItem>>(File.ReadAllText(FilePath));
            if (items is { Count: 7 })
                return items;
        }
        return Defaults();
    }

    public static void Save(List<StyleItem> items)
    {
        var json = JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(FilePath, json);
    }

    static List<StyleItem> Defaults() => new()
    {
        new() { Name = "Архаичная-устаревшая манера", Prompt = Prompts.Archaic },
        new() { Name = "Аристократический слог", Prompt = Prompts.Aristocratic },
        new() { Name = "Грамотная речь", Prompt = Prompts.Grammar },
        new() { Name = "Любитель англицизмов", Prompt = Prompts.Anglicism },
        new() { Name = "Быдло", Prompt = Prompts.Street },
        new() { Name = "Ваш вариант #1", Prompt = "" },
        new() { Name = "Ваш вариант #2", Prompt = "" }
    };
}
