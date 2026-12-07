using Tyuiu.YampolskiiMO.Sprint6.Task6.V6.Lib;

namespace Tyuiu.YampolskiiMO.Sprint6.Task6.V6;

public sealed class FormMain : Form
{
    private string? inputPath;
    private readonly TextBox textBoxIn = CreateTextBox("textBoxIn");
    private readonly TextBox textBoxOut = CreateTextBox("textBoxOut");

    public FormMain()
    {
        Text = "Спринт 6 | Task 6 | Вариант 6 | Ямпольский М. О.";
        ClientSize = new(800, 470);
        MinimumSize = new(620, 340);
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Font;

        GroupBox task = new() { Text = "Условие", Dock = DockStyle.Top, Height = 62 };
        task.Controls.Add(new Label { Text = "Открыть текстовый файл и вывести слова, содержащие букву b.", Dock = DockStyle.Fill, Padding = new(8) });
        FlowLayoutPanel commands = new() { Dock = DockStyle.Top, Height = 42, Padding = new(6) };
        Button open = new() { Text = "Открыть файл", AutoSize = true };
        Button done = new() { Text = "Выполнить", AutoSize = true, Enabled = false };
        Button help = new() { Text = "Справка", AutoSize = true };
        Label fileName = new() { AutoSize = true, Margin = new(8, 7, 0, 0) };
        commands.Controls.AddRange([open, done, help, fileName]);

        GroupBox output = new() { Text = "Вывод данных", Dock = DockStyle.Fill, Padding = new(8) };
        SplitContainer panels = new()
        {
            Dock = DockStyle.Fill, Orientation = Orientation.Horizontal,
            Size = new(780, 330), SplitterDistance = 165
        };
        GroupBox inputGroup = new() { Dock = DockStyle.Fill, Text = "Исходный текст" };
        inputGroup.Controls.Add(textBoxIn);
        GroupBox resultGroup = new() { Dock = DockStyle.Fill, Text = "Найденные слова" };
        resultGroup.Controls.Add(textBoxOut);
        panels.Panel1.Controls.Add(inputGroup);
        panels.Panel2.Controls.Add(resultGroup);
        output.Controls.Add(panels);
        Controls.AddRange([output, commands, task]);
        AcceptButton = done;

        open.Click += (_, _) =>
        {
            using OpenFileDialog dialog = new()
            {
                FileName = "InPutFileTask6V6.txt",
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
            string text = File.ReadAllText(inputPath);
            textBoxIn.Text = text;
            textBoxOut.Text = new DataService().CollectWords(text);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or FormatException or OverflowException)
        {
            MessageBox.Show(this, error.Message, "Ошибка чтения данных");
        }
    }

    private static TextBox CreateTextBox(string name) => new()
    {
        Name = name, Dock = DockStyle.Fill, Multiline = true,
        ReadOnly = true, ScrollBars = ScrollBars.Vertical
    };
}
