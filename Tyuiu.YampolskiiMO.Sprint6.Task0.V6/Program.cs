namespace Tyuiu.YampolskiiMO.Sprint6.Task0.V6;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormMain());
    }
}
