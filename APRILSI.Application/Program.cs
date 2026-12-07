using WinFormsApp = System.Windows.Forms.Application;

namespace APRILSI.Application
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            WinFormsApp.Run(new Form1());
        }
    }
}