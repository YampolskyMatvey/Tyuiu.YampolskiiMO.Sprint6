using Tyuiu.YampolskiiMO.Sprint6.Task5.V28.Lib;

namespace Tyuiu.YampolskiiMO.Sprint6.Task5.V28;

public sealed class FormMain : Form
{
    private string? inputPath;
    private readonly DataGridView table = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
        RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };
    private readonly Panel chart = new() { Dock = DockStyle.Fill, BackColor = Color.White };
    private double[] chartValues = [];

    public FormMain()
    {
        Text = "Спринт 6 | Task 5 | Вариант 28 | Ямпольский М. О.";
        ClientSize = new(800, 470);
        MinimumSize = new(620, 340);
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Font;

        GroupBox task = new() { Text = "Условие", Dock = DockStyle.Top, Height = 62 };
        task.Controls.Add(new Label { Text = "Прочитать числа из файла, выбрать числа меньше 10 и построить диаграмму.", Dock = DockStyle.Fill, Padding = new(8) });
        FlowLayoutPanel commands = new() { Dock = DockStyle.Top, Height = 42, Padding = new(6) };
        Button open = new() { Text = "Открыть файл", AutoSize = true };
        Button done = new() { Text = "Выполнить", AutoSize = true, Enabled = false };
        Button help = new() { Text = "Справка", AutoSize = true };
        Label fileName = new() { AutoSize = true, Margin = new(8, 7, 0, 0) };
        commands.Controls.AddRange([open, done, help, fileName]);

        GroupBox output = new() { Text = "Вывод данных", Dock = DockStyle.Fill, Padding = new(8) };
        SplitContainer panels = new() { Dock = DockStyle.Fill, Size = new(780, 330), SplitterDistance = 270 };
        table.Columns.Add("Source", "Все значения");
        table.Columns.Add("Filtered", "Меньше 10");
        panels.Panel1.Controls.Add(table);
        panels.Panel2.Controls.Add(chart);
        output.Controls.Add(panels);
        chart.Paint += DrawChart;
        chart.Resize += (_, _) => chart.Invalidate();
        Controls.AddRange([output, commands, task]);
        AcceptButton = done;

        open.Click += (_, _) =>
        {
            using OpenFileDialog dialog = new()
            {
                FileName = "InPutFileTask5V28.txt",
                Filter = "Файлы данных (*.txt;*.csv)|*.txt;*.csv|Все файлы (*.*)|*.*"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;
            inputPath = dialog.FileName;
            fileName.Text = Path.GetFileName(inputPath);
            done.Enabled = true;
        };
        done.Click += (_, _) => RunTask();
        help.Click += (_, _) => MessageBox.Show(this, "Выполнил Ямпольский Матвей.", "Справка");
    }

    private void RunTask()
    {
        if (inputPath is null)
            return;

        try
        {
            DataService service = new();
            double[] values = service.ReadValues(inputPath);
            chartValues = service.LoadFromDataFile(inputPath);
            table.Rows.Clear();
            for (int i = 0; i < values.Length; i++)
            {
                string filtered = i < chartValues.Length ? chartValues[i].ToString("F3") : "";
                table.Rows.Add(values[i].ToString("F3"), filtered);
            }
            chart.Invalidate();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or FormatException or OverflowException)
        {
            MessageBox.Show(this, error.Message, "Ошибка чтения данных");
        }
    }

    private void DrawChart(object? sender, PaintEventArgs e)
    {
        if (chartValues.Length == 0)
            return;

        float width = chart.ClientSize.Width - 40;
        float height = chart.ClientSize.Height - 30;
        if (width <= 0 || height <= 0)
            return;

        double minimum = Math.Min(0, chartValues.Min());
        double maximum = Math.Max(0, chartValues.Max());
        double range = maximum > minimum ? maximum - minimum : 1;
        float Y(double value) => 12 + height * (float)((maximum - value) / range);
        float baseline = Y(0);
        float step = width / chartValues.Length;
        e.Graphics.DrawLine(Pens.Gray, 24, baseline, 24 + width, baseline);
        e.Graphics.DrawString("0", Font, Brushes.DimGray, 6, baseline - 8);
        for (int i = 0; i < chartValues.Length; i++)
        {
            float y = Y(chartValues[i]);
            e.Graphics.FillRectangle(Brushes.RoyalBlue, 24 + i * step + step * 0.1f,
                Math.Min(baseline, y), step * 0.8f, Math.Max(1, Math.Abs(y - baseline)));
        }
    }
}
