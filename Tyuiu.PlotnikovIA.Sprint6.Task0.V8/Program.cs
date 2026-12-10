
using Tyuiu.PlotnikovIA.Sprint6.Task0.V24.Lib;

namespace Tyuiu.PlotnikovIA.Sprint6.Task0.V24
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {

            ApplicationConfiguration.Initialize();
            Application.Run(new FormMain());
        }


    }
}