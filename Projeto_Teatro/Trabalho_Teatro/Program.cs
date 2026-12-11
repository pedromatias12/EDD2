using System;
using System.Windows.Forms;

namespace Trabalho_Teatro
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.Run(
                new FormTeatro()
            );
        }
    }
}