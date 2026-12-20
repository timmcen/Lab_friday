using Feedback.Core;
namespace Feedback.Maui;
public partial class MainPage : ContentPage
{
    private FeedbackViewModel? vm;
    private bool started;
    private bool closed;
    public MainPage() => InitializeComponent();
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (started) return;
        started = true;
        try
        {
            string assets = Path.Combine(FileSystem.Current.AppDataDirectory, "Model");
            Directory.CreateDirectory(assets);
            foreach (string name in new[] { "Sentiment.onnx", "Vocabulary.json", "Checks.json" })
            {
                using Stream input = await FileSystem.Current.OpenAppPackageFileAsync(name);
                await using FileStream output = File.Create(Path.Combine(assets, name));
                await input.CopyToAsync(output);
            }
            if (closed) return;
            vm = new FeedbackViewModel(assets, Path.Combine(FileSystem.Current.AppDataDirectory, "history.json"));
            vm.EngineName = "ML.NET";
            BindingContext = vm;
            await vm.LoadAsync();
        }
        catch (Exception ex)
        {
            if (!closed) Content = new Label { Text = "Не удалось подготовить модель: " + ex.Message, Margin = 24 };
        }
    }
    public async Task ShutdownAsync()
    {
        closed = true;
        if (vm is not null) await vm.ShutdownAsync();
    }
}
