using System.Drawing;
using System.Windows.Forms;
using static SyntxStylizer.Theme;

namespace SyntxStylizer;

public class SettingsForm : Form
{
    public event Action<AppSettings> Saved;

    readonly AppSettings current;
    readonly TextBox baseUrl = new();
    readonly TextBox endpoint = new();
    readonly TextBox model = new();
    readonly TextBox apiKey = new();
    readonly NumericUpDown fontSize = new();
    readonly Label status = new();
    readonly Button saveButton;
    readonly Button testButton;

    public SettingsForm(AppSettings settings)
    {
        current = settings;

        Text = "Настройки подключения";
        BackColor = Bg;
        ForeColor = Ink;
        Font = new Font("Segoe UI", 9.5f);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(520, 490);

        var y = 20;
        AddField("Base URL", baseUrl, settings.BaseUrl, false, ref y);
        AddField("Endpoint path", endpoint, settings.EndpointPath, false, ref y);
        AddField("Модель", model, settings.Model, false, ref y);
        AddField("API-ключ", apiKey, settings.ApiKey, true, ref y);
        AddFontSizeField(settings.FontSize, ref y);

        status.SetBounds(24, y + 4, 472, 60);
        status.ForeColor = Muted;
        Controls.Add(status);

        saveButton = MakeButton("Сохранить настройки", Accent, AccentHover);
        saveButton.Location = new Point(24, 430);
        saveButton.Click += (_, _) => Save();

        testButton = MakeButton("Проверить подключение", ButtonBack, ButtonHover);
        testButton.Location = new Point(216, 430);
        testButton.Click += async (_, _) => await TestAsync();

        Controls.Add(saveButton);
        Controls.Add(testButton);
    }

    void AddField(string caption, TextBox box, string value, bool secret, ref int y)
    {
        Controls.Add(new Label { Text = caption, ForeColor = Muted, AutoSize = true, Location = new Point(24, y) });

        box.Text = value;
        box.Location = new Point(24, y + 22);
        box.Size = new Size(472, 28);
        box.BackColor = Field;
        box.ForeColor = Ink;
        box.BorderStyle = BorderStyle.FixedSingle;
        box.UseSystemPasswordChar = secret;
        Controls.Add(box);

        y += 66;
    }

    void AddFontSizeField(int value, ref int y)
    {
        Controls.Add(new Label { Text = "Размер шрифта текста", ForeColor = Muted, AutoSize = true, Location = new Point(24, y) });

        fontSize.Minimum = 8;
        fontSize.Maximum = 48;
        fontSize.Value = Math.Clamp(value, 8, 48);
        fontSize.Location = new Point(24, y + 22);
        fontSize.Size = new Size(120, 28);
        fontSize.BackColor = Field;
        fontSize.ForeColor = Ink;
        Controls.Add(fontSize);

        y += 66;
    }

    AppSettings ReadFromForm() => new()
    {
        BaseUrl = baseUrl.Text.Trim(),
        EndpointPath = endpoint.Text.Trim(),
        Model = model.Text.Trim(),
        ApiKey = apiKey.Text.Trim(),
        Temperature = current.Temperature,
        MaxTokens = current.MaxTokens,
        FontSize = (int)fontSize.Value
    };

    void Save()
    {
        var settings = ReadFromForm();
        if (!Uri.TryCreate(settings.BaseUrl, UriKind.Absolute, out _))
        {
            SetStatus("Base URL должен быть полным адресом, например https://host/api/v1", Error);
            return;
        }

        settings.Save();
        Saved?.Invoke(settings);
        SetStatus($"Настройки сохранены: {AppSettings.FilePath}", Success);
    }

    async Task TestAsync()
    {
        saveButton.Enabled = false;
        testButton.Enabled = false;
        SetStatus("Проверка подключения…", Muted);

        var (ok, message) = await ApiClient.TestConnectionAsync(ReadFromForm());
        SetStatus(message, ok ? Success : Error);

        saveButton.Enabled = true;
        testButton.Enabled = true;
    }

    void SetStatus(string text, Color color)
    {
        status.Text = text;
        status.ForeColor = color;
    }

    static Button MakeButton(string text, Color back, Color hover)
    {
        var b = new Button
        {
            Text = text,
            Size = new Size(180, 36),
            FlatStyle = FlatStyle.Flat,
            BackColor = back,
            ForeColor = Ink,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        b.FlatAppearance.BorderColor = Border;
        b.FlatAppearance.MouseOverBackColor = hover;
        b.FlatAppearance.MouseDownBackColor = hover;
        return b;
    }
}
