namespace Tyuiu.EsikovKD.Sprint6.Task1.V20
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
