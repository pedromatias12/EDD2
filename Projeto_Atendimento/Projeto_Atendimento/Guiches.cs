using System.Collections.Generic;

namespace Trabalho_Atendimento
{
    internal class Guiches
    {
        private List<Guiche> listaGuiches;

        public List<Guiche> ListaGuiches
        {
            get => listaGuiches;
        }

        public Guiches()
        {
            this.listaGuiches =
                new List<Guiche>();
        }

        public void adicionar(
            Guiche guiche)
        {
            this.listaGuiches.Add(
                guiche
            );
        }

        public Guiche? buscar(int id)
        {
            foreach (Guiche guiche
                     in this.listaGuiches)
            {
                if (guiche.Id == id)
                {
                    return guiche;
                }
            }

            return null;
        }
    }
}