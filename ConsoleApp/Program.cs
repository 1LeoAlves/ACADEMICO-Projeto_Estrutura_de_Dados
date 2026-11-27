using System;
using System.Windows.Forms;
using ConsoleApp.Forms;

namespace ConsoleApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}