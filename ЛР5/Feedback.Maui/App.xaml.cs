namespace Feedback.Maui;
public partial class App : Application
{
    public App() => InitializeComponent();
    protected override Window CreateWindow(IActivationState? activationState)
    {
        MainPage page = new MainPage();
        Window window = new Window(page) { Title = "Отзывы о заездах", Width = 1080, Height = 850 };
        window.Destroying += async (_, _) => await page.ShutdownAsync();
        return window;
    }
}
