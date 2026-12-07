namespace Tyuiu.YampolskiiMO.Sprint6.Task0.V6;

partial class FormMain
{
    private TextBox textBoxVarX = null!;
    private TextBox textBoxResult = null!;

    private void InitializeComponent()
    {
        GroupBox groupBoxTask = new() { Text = "Условие", Location = new(12, 12), Size = new(566, 104) };
        Label labelTask = new()
        {
            Text = "Вычислить значение выражения y = x / √(x² + x) при x = 3.\nРезультат округлить до трёх знаков после запятой.",
            Location = new(12, 28),
            Size = new(532, 50)
        };

        GroupBox groupBoxInput = new() { Text = "Ввод данных", Location = new(12, 124), Size = new(274, 90) };
        Label labelX = new() { Text = "Переменная X", Location = new(12, 24), AutoSize = true, TabIndex = 0 };
        textBoxVarX = new() { Name = "textBoxVarX", Text = "3", Location = new(12, 48), Size = new(248, 23), TabIndex = 1 };

        GroupBox groupBoxOutput = new() { Text = "Вывод данных", Location = new(298, 124), Size = new(280, 90) };
        Label labelResult = new() { Text = "Результат", Location = new(12, 24), AutoSize = true, TabIndex = 0 };
        textBoxResult = new() { Name = "textBoxResult", ReadOnly = true, Location = new(12, 48), Size = new(252, 23), TabIndex = 1 };

        Button buttonHelp = new() { Name = "buttonHelp", Text = "Справка", Location = new(12, 226), Size = new(96, 32) };
        Button buttonDone = new() { Name = "buttonDone", Text = "Выполнить", Location = new(462, 226), Size = new(116, 32) };
        buttonHelp.Click += ButtonHelp_Click;
        buttonDone.Click += ButtonDone_Click;

        SuspendLayout();
        groupBoxTask.Controls.Add(labelTask);
        groupBoxInput.Controls.AddRange([labelX, textBoxVarX]);
        groupBoxOutput.Controls.AddRange([labelResult, textBoxResult]);
        Controls.AddRange([groupBoxTask, groupBoxInput, groupBoxOutput, buttonHelp, buttonDone]);
        AcceptButton = buttonDone;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new(590, 270);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Спринт 6 | Task 0 | Вариант 6 | Ямпольский М. О.";
        ResumeLayout(false);
    }
}
