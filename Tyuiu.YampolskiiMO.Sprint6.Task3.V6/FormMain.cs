using Tyuiu.YampolskiiMO.Sprint6.Task3.V6.Lib;

namespace Tyuiu.YampolskiiMO.Sprint6.Task3.V6;

public sealed class FormMain : Form
{
    private readonly int[,] source = { { -2, -10, -8, 11, 1 }, { -15, -9, -4, -15, 18 }, { -15, 12, 7, 6, 9 },
        { -14, -10, 10, 18, -5 }, { -1, 7, -19, -19, -4 } };

    public FormMain()
    {
        Text = "Спринт 6 | Task 3 | Вариант 6 | Ямпольский М. О.";
        ClientSize = new(740, 330);
        MinimumSize = new(600, 300);
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Font;

        GroupBox task = new() { Text = "Условие", Dock = DockStyle.Top, Height = 62 };
        task.Controls.Add(new Label { Text = "Заменить чётные элементы третьей строки матрицы на 0.",
            Dock = DockStyle.Fill, Padding = new(8) });
        FlowLayoutPanel commands = new() { Dock = DockStyle.Top, Height = 40, Padding = new(6) };
        Button done = new() { Text = "Выполнить", AutoSize = true };
        Button help = new() { Text = "Справка", AutoSize = true };
        commands.Controls.AddRange([done, help]);

        DataGridView input = CreateGrid();
        DataGridView output = CreateGrid();
        GroupBox inputGroup = new() { Text = "Ввод данных", Dock = DockStyle.Fill };
        inputGroup.Controls.Add(input);
        GroupBox outputGroup = new() { Text = "Вывод данных", Dock = DockStyle.Fill };
        outputGroup.Controls.Add(output);
        TableLayoutPanel grids = new() { ColumnCount = 2, RowCount = 1, Dock = DockStyle.Fill };
        grids.ColumnStyles.Add(new(SizeType.Percent, 50));
        grids.ColumnStyles.Add(new(SizeType.Percent, 50));
        grids.Controls.Add(inputGroup, 0, 0);
        grids.Controls.Add(outputGroup, 1, 0);

        Controls.AddRange([grids, commands, task]);
        AcceptButton = done;
        ShowMatrix(input, source);
        done.Click += (_, _) => ShowMatrix(output, new DataService().Calculate(source));
        help.Click += (_, _) => MessageBox.Show(this, "Выполнил Ямпольский Матвей.", "Справка");
    }

    private static DataGridView CreateGrid() => new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, RowHeadersVisible = false,
        AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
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
}
