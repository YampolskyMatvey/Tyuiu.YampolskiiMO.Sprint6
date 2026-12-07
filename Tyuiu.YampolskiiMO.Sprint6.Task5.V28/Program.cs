namespace Tyuiu.YampolskiiMO.Sprint6.Task5.V28;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormMain());
    }
}
