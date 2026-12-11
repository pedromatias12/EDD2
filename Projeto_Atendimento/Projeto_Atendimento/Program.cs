using Projeto_Atendimento;
using System;
using System.Windows.Forms;

namespace Trabalho_Atendimento
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.Run(
                new FormAtendimento()
            );
        }
    }
}