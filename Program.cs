using System.IO;
using System.Windows.Forms;

namespace SyntxStylizer;

static class Program
{
    static readonly string LogPath = Path.Combine(AppContext.BaseDirectory, "error.log");

    [STAThread]
    static void Main()
    {
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => Report(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) => Report(e.ExceptionObject as Exception);

        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }

    static void Report(Exception ex)
    {
        var text = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}\n{ex}\n\n";
        File.AppendAllText(LogPath, text);
        MessageBox.Show($"Ошибка программы. Подробности записаны в error.log.\n\n{ex?.Message}", "Помощник", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
