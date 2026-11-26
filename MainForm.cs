using System.Drawing;
using System.Windows.Forms;
using static SyntxStylizer.Theme;

namespace SyntxStylizer;

public class MainForm : Form
{
    const int MaxChars = 10000;
    const int ToastHoldMs = 1500;
    const int ToastTotalMs = 2500;
    const int MinSidebarWidth = 240;
    const int MaxSidebarWidth = 560;
    const int HandleWidth = 6;
    const int SidebarMargin = 20;
    const string Hint = "Перед вами заданы кнопки с настройками стилистики текста: вы можете их изменить и исправить под свои нужды.";

    readonly TextBox textBox = new();
    readonly Label counter = new();
    readonly Button restoreButton = new();
    readonly Panel sidebar = new() { Dock = DockStyle.Right, Width = 300, BackColor = Side };
    readonly Panel resizeHandle = new() { Width = HandleWidth, Cursor = Cursors.VSplit, BackColor = Border };
    readonly Label hintLabel = new();
    readonly Panel divider = new() { BackColor = Border, Height = 1 };
    readonly List<Button> styleButtons = new();
    readonly List<Button> gearButtons = new();
    readonly List<Button> toolButtons = new();
    readonly Label toast = new();
    readonly System.Windows.Forms.Timer toastTimer = new() { Interval = 50 };
    readonly List<StyleItem> styles = StyleStore.Load();
    Font textFont;
    int toastElapsed;
    string previousText;
    bool busy;
    bool resizing;
    int lastMouseX;

    public MainForm()
    {
        Text = "Авторская мастерская — Помощник";
        BackColor = Bg;
        ForeColor = Ink;
        Font = new Font("Segoe UI", 9.5f);
        ClientSize = new Size(1040, 720);
        MinimumSize = new Size(820, 600);
        StartPosition = FormStartPosition.CenterScreen;
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

        Controls.Add(BuildContent());
        Controls.Add(BuildSidebar());
        Controls.Add(BuildHeader());
        Controls.Add(BuildFooter());
        Controls.Add(resizeHandle);
        resizeHandle.BringToFront();

        Shown += (_, _) => PlaceResizeHandle();
        sidebar.SizeChanged += (_, _) => PlaceResizeHandle();
        sidebar.LocationChanged += (_, _) => PlaceResizeHandle();

        resizeHandle.MouseDown += (_, e) =>
        {
            if (e.Button != MouseButtons.Left) return;
            resizing = true;
            resizeHandle.Capture = true;
            lastMouseX = Cursor.Position.X;
        };
        resizeHandle.MouseMove += (_, _) =>
        {
            if (!resizing) return;
            int dx = Cursor.Position.X - lastMouseX;
            lastMouseX = Cursor.Position.X;
            sidebar.Width = Math.Clamp(sidebar.Width - dx, MinSidebarWidth, MaxSidebarWidth);
        };
        resizeHandle.MouseUp += (_, _) =>
        {
            resizing = false;
            resizeHandle.Capture = false;
        };
    }

    Control BuildHeader()
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = Bg, Padding = new Padding(24, 19, 24, 19) };

        var subtitle = new Label
        {
            Text = "АВТОРСКАЯ МАСТЕРСКАЯ",
            ForeColor = Muted,
            Font = new Font("Segoe UI", 7.5f),
            AutoSize = true,
            Location = new Point(84, 18)
        };
        var title = new Label
        {
            Text = "Помощник",
            ForeColor = Ink,
            Font = new Font("Georgia", 17f, FontStyle.Regular),
            AutoSize = true,
            Location = new Point(82, 32)
        };
        var mark = new Label
        {
            Text = "✎",
            ForeColor = Ink,
            BackColor = Accent,
            Font = new Font("Segoe UI Symbol", 14f),
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(44, 44),
            Location = new Point(24, 14)
        };

        var close = MakeButton("Закрыть", ButtonBack, ButtonHover, () => Close());
        close.Dock = DockStyle.Right;
        close.Width = 110;

        header.Controls.Add(close);
        header.Controls.Add(title);
        header.Controls.Add(subtitle);
        header.Controls.Add(mark);
        return header;
    }

    Control BuildContent()
    {
        var content = new Panel { Dock = DockStyle.Fill, BackColor = Bg, Padding = new Padding(24, 12, 24, 20) };

        textBox.Multiline = true;
        textBox.ScrollBars = ScrollBars.Vertical;
        textBox.MaxLength = MaxChars;
        textBox.Dock = DockStyle.Fill;
        textBox.BorderStyle = BorderStyle.FixedSingle;
        textBox.BackColor = Field;
        textBox.ForeColor = Ink;
        ApplySettings(AppSettings.Load());
        textBox.TextChanged += (_, _) => UpdateCounter();

        restoreButton.Text = "Вернуть прежний";
        restoreButton.Size = new Size(170, 30);
        restoreButton.Dock = DockStyle.Left;
        restoreButton.FlatStyle = FlatStyle.Flat;
        restoreButton.BackColor = ButtonBack;
        restoreButton.ForeColor = Ink;
        restoreButton.Cursor = Cursors.Hand;
        restoreButton.Enabled = false;
        restoreButton.FlatAppearance.BorderColor = Border;
        restoreButton.FlatAppearance.MouseOverBackColor = ButtonHover;
        restoreButton.Click += (_, _) => RestorePrevious();

        counter.Dock = DockStyle.Right;
        counter.Width = 200;
        counter.TextAlign = ContentAlignment.MiddleRight;
        counter.ForeColor = Muted;
        counter.Font = new Font("Segoe UI", 8.5f);
        UpdateCounter();

        var bottomBar = new Panel { Dock = DockStyle.Bottom, Height = 36, BackColor = Bg, Padding = new Padding(0, 4, 0, 0) };
        bottomBar.Controls.Add(counter);
        bottomBar.Controls.Add(restoreButton);

        toast.Text = "Запрос выполнен";
        toast.Size = new Size(240, 40);
        toast.TextAlign = ContentAlignment.MiddleCenter;
        toast.Font = new Font("Segoe UI", 10f);
        toast.Visible = false;
        toastTimer.Tick += (_, _) => TickToast();

        content.Controls.Add(textBox);
        content.Controls.Add(bottomBar);
        content.Controls.Add(toast);
        return content;
    }

    Control BuildSidebar()
    {
        hintLabel.Text = Hint;
        hintLabel.ForeColor = Muted;
        hintLabel.Font = new Font("Segoe UI", 8.5f);
        hintLabel.Location = new Point(SidebarMargin, 20);
        hintLabel.Height = 60;
        sidebar.Controls.Add(hintLabel);

        for (int i = 0; i < styles.Count; i++)
        {
            int index = i;
            var button = MakeButton(styles[i].Name, ButtonBack, ButtonHover, () => RunStyle(index));
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(14, 0, 0, 0);
            button.Font = new Font("Segoe UI", 9.5f);
            styleButtons.Add(button);

            var gear = MakeButton("⚙", ButtonBack, ButtonHover, () => EditStyle(index));
            gear.Font = new Font("Segoe UI Symbol", 11f);
            gearButtons.Add(gear);

            sidebar.Controls.Add(button);
            sidebar.Controls.Add(gear);
        }

        sidebar.Controls.Add(divider);

        string[] tools = { "Проверка орфографии", "Предложение по стилизации" };
        Action[] toolActions = { () => Transform(Prompts.Spelling), () => Transform(Prompts.Style) };
        for (int i = 0; i < tools.Length; i++)
        {
            var button = MakeButton(tools[i], ButtonBack, ButtonHover, toolActions[i]);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(14, 0, 0, 0);
            button.Font = new Font("Segoe UI", 9.5f);
            toolButtons.Add(button);
            sidebar.Controls.Add(button);
        }

        sidebar.SizeChanged += (_, _) => LayoutSidebar();
        LayoutSidebar();
        return sidebar;
    }

    void LayoutSidebar()
    {
        int inner = sidebar.ClientSize.Width - SidebarMargin * 2;
        hintLabel.SetBounds(SidebarMargin, 20, inner, 60);

        int y = 88;
        for (int i = 0; i < styleButtons.Count; i++)
        {
            styleButtons[i].SetBounds(SidebarMargin, y, inner - 46, 40);
            gearButtons[i].SetBounds(SidebarMargin + inner - 40, y, 40, 40);
            y += 46;
        }

        y += 8;
        divider.SetBounds(SidebarMargin, y, inner, 1);
        y += 24;

        foreach (var button in toolButtons)
        {
            button.SetBounds(SidebarMargin, y, inner, 40);
            y += 46;
        }
    }

    void PlaceResizeHandle()
    {
        resizeHandle.SetBounds(sidebar.Left - HandleWidth, sidebar.Top, HandleWidth, sidebar.Height);
        resizeHandle.BringToFront();
    }

    Control BuildFooter()
    {
        var footer = new Panel { Dock = DockStyle.Bottom, Height = 72, BackColor = Bg, Padding = new Padding(24, 14, 24, 14) };
        var settings = MakeButton("Настройка подключения", Accent, AccentHover, OpenSettings);
        settings.Dock = DockStyle.Fill;
        footer.Controls.Add(settings);
        return footer;
    }

    void OpenSettings()
    {
        using var dialog = new SettingsForm(AppSettings.Load());
        dialog.Saved += ApplySettings;
        dialog.ShowDialog(this);
    }

    void ApplySettings(AppSettings settings)
    {
        var next = new Font("Georgia", settings.FontSize);
        textBox.Font = next;
        textFont?.Dispose();
        textFont = next;
    }

    void EditStyle(int index)
    {
        var item = styles[index];
        using var dialog = new StyleEditForm(item.Name, item.Prompt);
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        item.Name = dialog.StyleName;
        item.Prompt = dialog.StylePrompt;
        StyleStore.Save(styles);
        styleButtons[index].Text = item.Name;
    }

    void RunStyle(int index)
    {
        var style = styles[index];
        if (string.IsNullOrWhiteSpace(style.Prompt))
        {
            MessageBox.Show(this, "Для этой кнопки ещё не задан промт. Нажмите шестерёнку рядом с ней и заполните его.", "Помощник", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        Transform(style.Prompt);
    }

    async void Transform(string instruction)
    {
        if (busy) return;

        var original = textBox.Text;
        var source = original.Trim();
        if (source.Length == 0)
        {
            MessageBox.Show(this, "Введите текст в поле.", "Помощник", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        busy = true;
        Cursor = Cursors.WaitCursor;
        var (ok, result) = await ApiClient.CompleteAsync(AppSettings.Load(), $"{instruction}\n{source}");
        Cursor = Cursors.Default;
        busy = false;

        if (!ok)
        {
            MessageBox.Show(this, result, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        previousText = original;
        textBox.Text = result;
        restoreButton.Enabled = true;
        ShowToast();
    }

    void ShowToast()
    {
        toastElapsed = 0;
        toast.BackColor = Accent;
        toast.ForeColor = Ink;
        toast.Location = new Point((toast.Parent.ClientSize.Width - toast.Width) / 2, toast.Parent.ClientSize.Height - toast.Height - 16);
        toast.BringToFront();
        toast.Visible = true;
        toastTimer.Start();
    }

    void TickToast()
    {
        toastElapsed += toastTimer.Interval;
        if (toastElapsed >= ToastTotalMs)
        {
            toastTimer.Stop();
            toast.Visible = false;
            return;
        }
        if (toastElapsed > ToastHoldMs)
        {
            float t = (toastElapsed - ToastHoldMs) / (float)(ToastTotalMs - ToastHoldMs);
            toast.BackColor = Blend(Accent, Field, t);
            toast.ForeColor = Blend(Ink, Field, t);
        }
    }

    static Color Blend(Color from, Color to, float t) => Color.FromArgb(
        (int)(from.R + (to.R - from.R) * t),
        (int)(from.G + (to.G - from.G) * t),
        (int)(from.B + (to.B - from.B) * t));

    void RestorePrevious()
    {
        if (previousText is null) return;

        textBox.Text = previousText;
        previousText = null;
        restoreButton.Enabled = false;
    }

    static Button MakeButton(string text, Color back, Color hover, Action onClick)
    {
        var b = new Button
        {
            Text = text,
            FlatStyle = FlatStyle.Flat,
            BackColor = back,
            ForeColor = Ink,
            Font = new Font("Segoe UI", 10f),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter,
            UseVisualStyleBackColor = false
        };
        b.FlatAppearance.BorderColor = Border;
        b.FlatAppearance.BorderSize = 1;
        b.FlatAppearance.MouseOverBackColor = hover;
        b.FlatAppearance.MouseDownBackColor = hover;
        b.Click += (_, _) => onClick?.Invoke();
        return b;
    }

    void UpdateCounter() => counter.Text = $"{textBox.TextLength} / {MaxChars}";
}
