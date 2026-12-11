using Projeto_Agenda;
using System;
using System.Windows.Forms;

namespace Trabalho_Agenda_Forms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.Run(
                new FormAgenda()
            );
        }
    }
}