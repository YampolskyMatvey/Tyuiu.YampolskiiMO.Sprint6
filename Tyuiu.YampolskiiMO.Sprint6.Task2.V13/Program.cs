namespace Tyuiu.YampolskiiMO.Sprint6.Task2.V13;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormMain());
    }
}
