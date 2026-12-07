namespace Tyuiu.YampolskiiMO.Sprint6.Task1.V30;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormMain());
    }
}
