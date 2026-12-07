namespace Tyuiu.YampolskiiMO.Sprint6.Task4.V27;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormMain());
    }
}
