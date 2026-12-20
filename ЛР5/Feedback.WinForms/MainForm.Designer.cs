namespace Feedback.WinForms;
partial class MainForm
{
    private System.ComponentModel.IContainer? components;
    private TextBox txtInput = null!, txtDebug = null!;
    private ComboBox cmbEngine = null!;
    private CheckBox chkObserve = null!;
    private Button btnAnalyze = null!, btnBatch = null!, btnCancel = null!, btnSave = null!, btnLoad = null!, btnPing = null!;
    private Label lblResult = null!, lblStatus = null!, lblState = null!, lblPing = null!;
    private ProgressBar bar = null!;
    private DataGridView grid = null!;
    protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        Text = "Отзывы о заездах"; ClientSize = new Size(1120, 780); MinimumSize = new Size(1080, 700);
        Font = new Font("Segoe UI", 10); StartPosition = FormStartPosition.CenterScreen;
        // Отступы относятся только к расположению элементов формы.
        TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 1, RowCount = 10 };
        int[] heights = { 26, 78, 44, 24, 44, 72, 0, 38, 42, 42 };
        foreach (int height in heights) layout.RowStyles.Add(height == 0 ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.Absolute, height));
        Controls.Add(layout);
        layout.Controls.Add(new Label { Text = "Отзыв о тренировочном заезде", AutoSize = true }, 0, 0);
        txtInput = new TextBox { Name = "txtInput", Multiline = true, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical }; layout.Controls.Add(txtInput, 0, 1);
        FlowLayoutPanel commands = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        cmbEngine = new ComboBox { Width = 155, DropDownStyle = ComboBoxStyle.DropDownList };
        btnAnalyze = new Button { Text = "Анализировать", AutoSize = true }; btnBatch = new Button { Text = "24 примера", AutoSize = true };
        btnCancel = new Button { Text = "Отмена", AutoSize = true }; chkObserve = new CheckBox { Text = "Наблюдение: 100 мс на отзыв", AutoSize = true };
        commands.Controls.AddRange(new Control[] { cmbEngine, btnAnalyze, btnBatch, btnCancel, chkObserve }); layout.Controls.Add(commands, 0, 2);
        bar = new ProgressBar { Dock = DockStyle.Fill, Minimum = 0, Maximum = 100 }; layout.Controls.Add(bar, 0, 3);
        lblResult = new Label { Dock = DockStyle.Fill, AutoEllipsis = true }; layout.Controls.Add(lblResult, 0, 4);
        txtDebug = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical }; layout.Controls.Add(txtDebug, 0, 5);
        grid = new DataGridView { Name = "grid", Dock = DockStyle.Fill, AutoGenerateColumns = false, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Отзыв", DataPropertyName = "Text", FillWeight = 260 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Класс", DataPropertyName = "Label" });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Уверенность", DataPropertyName = "Confidence", DefaultCellStyle = new DataGridViewCellStyle { Format = "P1" } });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Вызов, мс", DataPropertyName = "InferenceMilliseconds", DefaultCellStyle = new DataGridViewCellStyle { Format = "F4" } });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Средство", DataPropertyName = "Engine" }); layout.Controls.Add(grid, 0, 6);
        FlowLayoutPanel history = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        btnSave = new Button { Text = "Сохранить историю", AutoSize = true }; btnLoad = new Button { Text = "Загрузить историю", AutoSize = true };
        btnPing = new Button { Text = "Проверить отклик", AutoSize = true }; lblPing = new Label { AutoSize = true, Padding = new Padding(8) };
        history.Controls.AddRange(new Control[] { btnSave, btnLoad, btnPing, lblPing }); layout.Controls.Add(history, 0, 7);
        lblState = new Label { Dock = DockStyle.Fill }; layout.Controls.Add(lblState, 0, 8);
        lblStatus = new Label { Dock = DockStyle.Fill }; layout.Controls.Add(lblStatus, 0, 9);
    }
}
