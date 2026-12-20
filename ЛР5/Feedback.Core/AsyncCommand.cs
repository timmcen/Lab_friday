using System.Windows.Input;
namespace Feedback.Core;
public sealed class AsyncCommand : ICommand
{
    private readonly Func<Task> execute;
    private readonly Func<bool> allowed;
    private readonly Action<Exception> onError;
    private bool running;
    public AsyncCommand(Func<Task> action, Func<bool> canExecute, Action<Exception> error)
    { execute = action; allowed = canExecute; onError = error; }
    public event EventHandler? CanExecuteChanged;
    public bool CanExecute(object? parameter) => !running && allowed();
    public async void Execute(object? parameter)
    {
        if (!CanExecute(parameter)) return;
        running = true; Refresh();
        try { await execute(); }
        catch (Exception ex) { onError(ex); }
        finally { running = false; Refresh(); }
    }
    public void Refresh() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
public sealed class SimpleCommand : ICommand
{
    private readonly Action execute;
    private readonly Func<bool> allowed;
    public SimpleCommand(Action action, Func<bool> canExecute) { execute = action; allowed = canExecute; }
    public event EventHandler? CanExecuteChanged;
    public bool CanExecute(object? parameter) => allowed();
    public void Execute(object? parameter) { if (CanExecute(parameter)) execute(); }
    public void Refresh() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
