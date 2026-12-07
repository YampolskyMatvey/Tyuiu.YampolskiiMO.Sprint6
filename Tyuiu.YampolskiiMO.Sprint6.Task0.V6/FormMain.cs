using Tyuiu.YampolskiiMO.Sprint6.Task0.V6.Lib;

namespace Tyuiu.YampolskiiMO.Sprint6.Task0.V6;

public partial class FormMain : Form
{
    public FormMain()
    {
        InitializeComponent();
    }

    private void ButtonDone_Click(object? sender, EventArgs e)
    {
        textBoxResult.Clear();

        if (!int.TryParse(textBoxVarX.Text, out int x) || x is -1 or 0)
        {
            MessageBox.Show(this, "Введите целое число, кроме −1 и 0.", "Ошибка ввода",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            textBoxVarX.Focus();
            return;
        }

        textBoxResult.Text = new DataService().Calculate(x).ToString("F3");
    }

    private void ButtonHelp_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(this, "Вычисление выражения y = x / √(x² + x).\nВыполнил Ямпольский Матвей.",
            "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
