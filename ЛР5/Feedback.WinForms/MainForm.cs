using Feedback.Core;
namespace Feedback.WinForms;
public partial class MainForm : Form
{
    private readonly FeedbackViewModel vm;
    public MainForm()
    {
        InitializeComponent();
        string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RaceFeedback.WinForms");
        vm = new FeedbackViewModel(Path.Combine(AppContext.BaseDirectory, "Assets"), Path.Combine(folder, "history.json"));
        txtInput.Text = vm.InputText; cmbEngine.DataSource = vm.Engines;
        vm.PropertyChanged += (_, _) => Render();
        txtInput.TextChanged += (_, _) => vm.InputText = txtInput.Text;
        cmbEngine.SelectedIndexChanged += (_, _) => vm.EngineName = cmbEngine.Text;
        chkObserve.CheckedChanged += (_, _) => vm.ObservationMode = chkObserve.Checked;
        btnAnalyze.Click += async (_, _) => await RunUiAsync(vm.AnalyzeOneAsync);
        btnBatch.Click += async (_, _) => await RunUiAsync(vm.AnalyzeBatchAsync);
        btnCancel.Click += (_, _) => vm.Cancel();
        btnSave.Click += async (_, _) => await RunUiAsync(vm.SaveAsync);
        btnLoad.Click += async (_, _) => await RunUiAsync(vm.LoadAsync);
        btnPing.Click += (_, _) => vm.Ping();
        Shown += async (_, _) => await RunUiAsync(vm.LoadAsync);
        FormClosing += ClosingForm;
        FormClosed += async (_, _) => await vm.ShutdownAsync();
        Render();
    }
    private async Task RunUiAsync(Func<Task> action)
    {
        try { await action(); }
        catch (Exception ex)
        {
            if (!IsDisposed) lblStatus.Text = "Ошибка: " + ex.Message;
        }
    }
    private void Render()
    {
        if (IsDisposed) return;
        btnAnalyze.Enabled = !vm.IsBusy && !string.IsNullOrWhiteSpace(txtInput.Text);
        btnBatch.Enabled = btnSave.Enabled = !vm.IsBusy;
        btnLoad.Enabled = !vm.IsBusy && !vm.IsDirty;
        btnCancel.Enabled = vm.CancelCommand.CanExecute(null);
        txtInput.Enabled = cmbEngine.Enabled = chkObserve.Enabled = !vm.IsBusy;
        bar.Style = vm.IsBusy && vm.Progress == 0 ? ProgressBarStyle.Marquee : ProgressBarStyle.Blocks;
        bar.Value = vm.Progress;
        lblResult.Text = vm.Result; lblStatus.Text = vm.Status;
        lblState.Text = vm.CountText + ". " + vm.SaveState; lblPing.Text = vm.PingText;
        txtDebug.Text = vm.DebugText;
        // Не создаём повторную копию строк на каждом уведомлении о прогрессе.
        if (grid.DataSource is not List<PredictionRecord> rows || rows.Count != vm.History.Count
            || !rows.SequenceEqual(vm.History))
            grid.DataSource = vm.History.ToList();
    }
    private void ClosingForm(object? sender, FormClosingEventArgs e)
    {
        if (vm.IsBusy) { e.Cancel = true; vm.Cancel(); return; }
        if (vm.IsDirty && MessageBox.Show("Результаты не сохранены. Закрыть окно?", "История",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) e.Cancel = true;
    }
}
