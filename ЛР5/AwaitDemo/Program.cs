namespace AwaitDemo;
internal static class Program
{
    [STAThread] private static void Main()
    { ApplicationConfiguration.Initialize(); Application.Run(new DemoForm()); }
}
public class DemoForm : Form
{
    private readonly Button start = new Button { Text = "Начать", Dock = DockStyle.Top };
    private readonly Label status = new Label { Text = "Введите текст во время ожидания", Dock = DockStyle.Top, Height = 32 };
    public DemoForm()
    {
        Text = "Ожидание без блокировки"; ClientSize = new Size(480, 180);
        Controls.Add(new TextBox { Dock = DockStyle.Bottom }); Controls.Add(status); Controls.Add(start);
        start.Click += StartClicked;
    }
    private async void StartClicked(object? sender, EventArgs e)
    {
        start.Enabled = false;
        status.Text = "Ждём две секунды";
        await Task.Delay(TimeSpan.FromSeconds(2));
        if (IsDisposed) return;
        status.Text = "Готово"; start.Enabled = true;
    }
}
