using Tyuiu.YampolskiiMO.Sprint6.Task4.V27.Lib;

namespace Tyuiu.YampolskiiMO.Sprint6.Task4.V27;

public sealed class FormMain : Form
{
    private readonly NumericUpDown start = new() { Minimum = -10000, Maximum = 10000, Value = -5, Width = 96 };
    private readonly NumericUpDown stop = new() { Minimum = -10000, Maximum = 10000, Value = 5, Width = 96 };
    private readonly TextBox table = new()
    {
        Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical
    };
    private readonly Panel graph = new() { Dock = DockStyle.Fill, BackColor = Color.White };
    private readonly SplitContainer result = new()
    {
        Dock = DockStyle.Fill, FixedPanel = FixedPanel.Panel1, Size = new(680, 270), SplitterDistance = 205
    };
    private double[] plottedValues = [];
    private int firstX;

    public FormMain()
    {
        Text = "Спринт 6 | Task 4 | Вариант 27 | Ямпольский М. О.";
        ClientSize = new(700, 460);
        MinimumSize = new(580, 400);
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Font;

        GroupBox task = new() { Text = "Условие", Dock = DockStyle.Top, Height = 74, Padding = new(10) };
        task.Controls.Add(new Label { Text = "Табулировать F(x) = cos(x)/(x + 1) − 1,3 cos(x) + 3x, построить график и сохранить таблицу.", Dock = DockStyle.Fill });
        GroupBox input = new() { Text = "Ввод данных", Dock = DockStyle.Top, Height = 73 };
        FlowLayoutPanel fields = new() { Dock = DockStyle.Fill, Padding = new(8) };
        Button done = new() { Text = "Выполнить", AutoSize = true };
        Button help = new() { Text = "Справка", AutoSize = true };
        Button save = new() { Text = "Сохранить", AutoSize = true };
        save.Click += SaveTable;
        fields.Controls.AddRange([new Label { Text = "Начало", AutoSize = true }, start,
            new Label { Text = "Конец", AutoSize = true }, stop, done, save, help]);
        input.Controls.Add(fields);

        GroupBox output = new() { Text = "Вывод данных", Dock = DockStyle.Fill, Padding = new(8) };
        result.Panel1.Controls.Add(table);
        result.Panel2.Controls.Add(graph);
        output.Controls.Add(result);
        graph.Paint += DrawGraph;
        graph.Resize += (_, _) => graph.Invalidate();
        Controls.AddRange([output, input, task]);
        AcceptButton = done;
        done.Click += Calculate;
        help.Click += (_, _) => MessageBox.Show(this, "Выполнил Ямпольский Матвей.", "Справка");
    }

    private void Calculate(object? sender, EventArgs e)
    {
        int first = (int)start.Value;
        int last = (int)stop.Value;
        if (first > last)
        {
            MessageBox.Show(this, "Начало диапазона должно быть не больше конца.", "Ошибка ввода");
            return;
        }

        double[] values = new DataService().GetMassFunction(first, last);
        table.Lines = ["x\ty", .. values.Select((value, index) => $"{first + index}\t{value:F2}")];
        firstX = first;
        plottedValues = values;
        graph.Invalidate();
    }

    private void SaveTable(object? sender, EventArgs e)
    {
        if (plottedValues.Length == 0)
        {
            MessageBox.Show(this, "Сначала выполните расчёт.", "Сохранение");
            return;
        }

        using SaveFileDialog dialog = new()
        {
            FileName = "OutPutFileTask4V27.txt",
            DefaultExt = "txt",
            Filter = "Текстовые файлы (*.txt)|*.txt",
            OverwritePrompt = true
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            File.WriteAllLines(dialog.FileName, table.Lines);
            MessageBox.Show(this, "Таблица сохранена.", "Сохранение");
        }
        catch (IOException error)
        {
            MessageBox.Show(this, error.Message, "Ошибка сохранения");
        }
        catch (UnauthorizedAccessException error)
        {
            MessageBox.Show(this, error.Message, "Ошибка сохранения");
        }
    }

    private void DrawGraph(object? sender, PaintEventArgs e)
    {
        if (plottedValues.Length == 0)
            return;

        float width = graph.ClientSize.Width - 56;
        float height = graph.ClientSize.Height - 46;
        if (width <= 0 || height <= 0)
            return;

        double minimum = Math.Min(plottedValues.Min(), 0);
        double maximum = Math.Max(plottedValues.Max(), 0);
        double range = maximum > minimum ? maximum - minimum : 1;
        float MapY(double value) => 15 + height * (float)((maximum - value) / range);
        float MapX(int index) => 35 + width * index / Math.Max(1, plottedValues.Length - 1);

        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        e.Graphics.DrawLine(Pens.Gray, 35, MapY(0), 35 + width, MapY(0));
        e.Graphics.DrawLine(Pens.Gray, 35, 15, 35, 15 + height);
        e.Graphics.DrawString("y", Font, Brushes.DimGray, 18, 12);
        e.Graphics.DrawString("x", Font, Brushes.DimGray, 38 + width, MapY(0));
        e.Graphics.DrawString(firstX.ToString(), Font, Brushes.DimGray, 35, 19 + height);
        if (plottedValues.Length > 1)
            e.Graphics.DrawString((firstX + plottedValues.Length - 1).ToString(),
                Font, Brushes.DimGray, 22 + width, 19 + height);

        PointF[] points = plottedValues.Select((value, index) => new PointF(MapX(index), MapY(value))).ToArray();
        using Pen line = new(Color.RoyalBlue, 2);
        if (points.Length > 1)
            e.Graphics.DrawLines(line, points);
        foreach (PointF point in points)
            e.Graphics.FillEllipse(Brushes.RoyalBlue, point.X - 2, point.Y - 2, 4, 4);
    }
}
