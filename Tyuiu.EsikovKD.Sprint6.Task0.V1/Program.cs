namespace Tyuiu.EsikovKD.Sprint6.Task0.V1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormMain_EKD());
        }
    }
}
