
using Tyuiu.PlotnikovIA.Sprint6.Task0.V8.Lib;

namespace Tyuiu.PlotnikovIA.Sprint6.Task0.V8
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