namespace Tyuiu.YampolskiiMO.Sprint6.Task7.V24;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormMain());
    }
}
