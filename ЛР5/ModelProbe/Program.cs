using System.Text.Json;
using Microsoft.ML.OnnxRuntime;
namespace ModelProbe;
internal static class Program
{
    [STAThread] private static void Main()
    { ApplicationConfiguration.Initialize(); Application.Run(new ProbeForm()); }
}
public class ProbeForm : Form
{
    private readonly Button run = new Button { Text = "Выполнить пример", Dock = DockStyle.Top, Height = 40 };
    private readonly Label result = new Label { Text = "Управление удобное и понятное", Dock = DockStyle.Fill };
    public ProbeForm()
    {
        Text = "Один вызов модели"; ClientSize = new Size(620, 150);
        Controls.Add(result); Controls.Add(run);
        run.Click += RunClicked;
    }
    private async void RunClicked(object? sender, EventArgs e)
    {
        run.Enabled = false;
        try
        {
            float p = await Task.Run(PredictExample);
            if (!IsDisposed) result.Text = $"Позитив: {p:P1}";
        }
        catch (Exception ex) { if (!IsDisposed) result.Text = ex.Message; }
        finally { if (!IsDisposed) run.Enabled = true; }
    }
    private static float PredictExample()
    {
        string folder = Path.Combine(AppContext.BaseDirectory, "Assets");
        string[] vocabulary = JsonSerializer.Deserialize<string[]>(
            File.ReadAllText(Path.Combine(folder, "Vocabulary.json")))!;
        // В этом примере задан один конкретный отзыв, а не произвольный текст.
        string[] words = { "управление", "удобное", "и", "понятное" };
        float[] features = vocabulary.Select(w => words.Contains(w) ? 1f : 0f).ToArray();
        using var session = new InferenceSession(Path.Combine(folder, "Sentiment.onnx"));
        using var input = OrtValue.CreateTensorValueFromMemory(features, new long[] { 1, vocabulary.Length });
        using var options = new RunOptions();
        using var outputs = session.Run(options, new[] { "features" }, new[] { input }, new[] { "probability" });
        return outputs[0].GetTensorDataAsSpan<float>()[0];
    }
}
