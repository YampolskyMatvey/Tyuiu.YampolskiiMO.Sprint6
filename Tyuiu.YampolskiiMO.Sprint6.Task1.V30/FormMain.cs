using Tyuiu.YampolskiiMO.Sprint6.Task1.V30.Lib;

namespace Tyuiu.YampolskiiMO.Sprint6.Task1.V30;

public sealed class FormMain : Form
{
    private readonly NumericUpDown start = new() { Minimum = -10000, Maximum = 10000, Value = -5, Width = 96 };
    private readonly NumericUpDown stop = new() { Minimum = -10000, Maximum = 10000, Value = 5, Width = 96 };
    private readonly TextBox result = new()
    {
        Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical
    };

    public FormMain()
    {
        Text = "Спринт 6 | Task 1 | Вариант 30 | Ямпольский М. О.";
        ClientSize = new(700, 460);
        MinimumSize = new(580, 400);
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Font;

        GroupBox task = new() { Text = "Условие", Dock = DockStyle.Top, Height = 74, Padding = new(10) };
        task.Controls.Add(new Label { Text = "Табулировать F(x) = (2x − 3) / (cos(x) − 2x) + 5x − 6 с шагом 1.", Dock = DockStyle.Fill });
        GroupBox input = new() { Text = "Ввод данных", Dock = DockStyle.Top, Height = 73 };
        FlowLayoutPanel fields = new() { Dock = DockStyle.Fill, Padding = new(8) };
        Button done = new() { Text = "Выполнить", AutoSize = true };
        Button help = new() { Text = "Справка", AutoSize = true };
        fields.Controls.AddRange([new Label { Text = "Начало", AutoSize = true }, start,
            new Label { Text = "Конец", AutoSize = true }, stop, done, help]);
        input.Controls.Add(fields);

        GroupBox output = new() { Text = "Вывод данных", Dock = DockStyle.Fill, Padding = new(8) };
        output.Controls.Add(result);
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
        result.Lines = ["x\ty", .. values.Select((value, index) => $"{first + index}\t{value:F2}")];
    }
}
