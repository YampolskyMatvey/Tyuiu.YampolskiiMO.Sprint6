using Tyuiu.YampolskiiMO.Sprint6.Task7.V24.Lib;

namespace Tyuiu.YampolskiiMO.Sprint6.Task7.V24;

public sealed class FormMain : Form
{
    private string? inputPath;
    private readonly DataGridView dataGridViewIn = CreateGrid("dataGridViewIn");
    private readonly DataGridView dataGridViewOut = CreateGrid("dataGridViewOut");
    private readonly Button save = new() { Text = "Сохранить", AutoSize = true, Enabled = false };
    private int[,]? resultMatrix;

    public FormMain()
    {
        Text = "Спринт 6 | Task 7 | Вариант 24 | Ямпольский М. О.";
        ClientSize = new(800, 470);
        MinimumSize = new(620, 340);
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Font;

        GroupBox task = new() { Text = "Условие", Dock = DockStyle.Top, Height = 62 };
        task.Controls.Add(new Label { Text = "Прочитать матрицу из CSV, заменить чётные числа во второй строке на 1 и сохранить результат.", Dock = DockStyle.Fill, Padding = new(8) });
        FlowLayoutPanel commands = new() { Dock = DockStyle.Top, Height = 42, Padding = new(6) };
        Button open = new() { Text = "Открыть файл", AutoSize = true };
        Button done = new() { Text = "Выполнить", AutoSize = true, Enabled = false };
        Button help = new() { Text = "Справка", AutoSize = true };
        Label fileName = new() { AutoSize = true, Margin = new(8, 7, 0, 0) };
        commands.Controls.AddRange([open, done, save, help, fileName]);

        GroupBox output = new() { Text = "Вывод данных", Dock = DockStyle.Fill, Padding = new(8) };
        TableLayoutPanel grids = new() { ColumnCount = 2, RowCount = 1, Dock = DockStyle.Fill };
        grids.ColumnStyles.Add(new(SizeType.Percent, 50));
        grids.ColumnStyles.Add(new(SizeType.Percent, 50));
        GroupBox input = new() { Text = "Исходная матрица", Dock = DockStyle.Fill };
        GroupBox result = new() { Text = "Результат", Dock = DockStyle.Fill };
        input.Controls.Add(dataGridViewIn);
        result.Controls.Add(dataGridViewOut);
        grids.Controls.Add(input, 0, 0);
        grids.Controls.Add(result, 1, 0);
        output.Controls.Add(grids);
        save.Click += SaveMatrix;
        Controls.AddRange([output, commands, task]);
        AcceptButton = done;

        open.Click += (_, _) =>
        {
            using OpenFileDialog dialog = new()
            {
                FileName = "InPutFileTask7V24.csv",
                Filter = "Файлы данных (*.txt;*.csv)|*.txt;*.csv|Все файлы (*.*)|*.*"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;
            inputPath = dialog.FileName;
            resultMatrix = null;
            save.Enabled = false;
            dataGridViewIn.Rows.Clear();
            dataGridViewOut.Rows.Clear();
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
            int[,] source = service.ReadMatrix(inputPath);
            int[,] updated = service.UpdateMatrix(source);
            ShowMatrix(dataGridViewIn, source);
            ShowMatrix(dataGridViewOut, updated);
            resultMatrix = updated;
            save.Enabled = true;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or FormatException or OverflowException)
        {
            MessageBox.Show(this, error.Message, "Ошибка чтения данных");
        }
    }

    private static DataGridView CreateGrid(string name) => new()
    {
        Name = name, Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
        RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    private static void ShowMatrix(DataGridView grid, int[,] matrix)
    {
        grid.Rows.Clear();
        grid.Columns.Clear();
        for (int col = 0; col < matrix.GetLength(1); col++)
            grid.Columns.Add($"C{col}", (col + 1).ToString());
        if (grid.Columns.Count == 0)
            return;

        for (int row = 0; row < matrix.GetLength(0); row++)
        {
            object[] values = new object[matrix.GetLength(1)];
            for (int col = 0; col < values.Length; col++)
                values[col] = matrix[row, col];
            grid.Rows.Add(values);
        }
    }

    private void SaveMatrix(object? sender, EventArgs e)
    {
        if (resultMatrix is null)
            return;

        using SaveFileDialog dialog = new()
        {
            FileName = "OutPutFileTask7.csv", DefaultExt = "csv",
            Filter = "Файлы CSV (*.csv)|*.csv", OverwritePrompt = true
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            using StreamWriter writer = new(dialog.FileName);
            for (int row = 0; row < resultMatrix.GetLength(0); row++)
            {
                string line = string.Join(";", Enumerable.Range(0, resultMatrix.GetLength(1))
                    .Select(col => resultMatrix[row, col].ToString(System.Globalization.CultureInfo.InvariantCulture)));
                writer.WriteLine(line);
            }

            MessageBox.Show(this, "Матрица сохранена.", "Сохранение");
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, error.Message, "Ошибка сохранения");
        }
    }
}
