using System.Drawing;
using System.Windows.Forms;
using static SyntxStylizer.Theme;

namespace SyntxStylizer;

public class StyleEditForm : Form
{
    readonly TextBox nameBox = new();
    readonly TextBox promptBox = new();

    public string StyleName { get; private set; }
    public string StylePrompt { get; private set; }

    public StyleEditForm(string name, string prompt)
    {
        Text = "Настройка кнопки";
        BackColor = Bg;
        ForeColor = Ink;
        Font = new Font("Segoe UI", 9.5f);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(640, 560);

        Controls.Add(new Label { Text = "Название кнопки", ForeColor = Muted, AutoSize = true, Location = new Point(24, 20) });
        nameBox.Text = name;
        nameBox.Location = new Point(24, 42);
        nameBox.Size = new Size(592, 28);
        StyleField(nameBox);
        Controls.Add(nameBox);

        Controls.Add(new Label { Text = "Промт (инструкция для модели)", ForeColor = Muted, AutoSize = true, Location = new Point(24, 84) });
        promptBox.Text = prompt;
        promptBox.Multiline = true;
        promptBox.ScrollBars = ScrollBars.Vertical;
        promptBox.Location = new Point(24, 106);
        promptBox.Size = new Size(592, 366);
        StyleField(promptBox);
        Controls.Add(promptBox);

        Controls.Add(new Label
        {
            Text = "Текст для обработки добавляется в конец промта. Строка «Исходный текст:» помогает модели отличить инструкцию от текста.",
            ForeColor = Muted,
            Location = new Point(24, 480),
            Size = new Size(592, 36)
        });

        var save = MakeButton("Сохранить", Accent, AccentHover);
        save.Location = new Point(24, 512);
        save.Click += (_, _) => Save();

        var cancel = MakeButton("Отмена", ButtonBack, ButtonHover);
        cancel.Location = new Point(216, 512);
        cancel.Click += (_, _) => Close();

        Controls.Add(save);
        Controls.Add(cancel);
    }

    void Save()
    {
        var name = nameBox.Text.Trim();
        if (name.Length == 0)
        {
            MessageBox.Show(this, "Название кнопки не может быть пустым.", "Помощник", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        StyleName = name;
        StylePrompt = promptBox.Text.Trim();
        DialogResult = DialogResult.OK;
    }

    static void StyleField(TextBox box)
    {
        box.BackColor = Field;
        box.ForeColor = Ink;
        box.BorderStyle = BorderStyle.FixedSingle;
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
