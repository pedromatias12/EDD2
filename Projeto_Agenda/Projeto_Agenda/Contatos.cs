using System.Collections.Generic;

namespace Trabalho_Agenda_Forms
{
    internal class Contatos
    {
        private List<Contato> agenda;

        public List<Contato> Agenda
        {
            get => agenda;
        }

        public Contatos()
        {
            this.agenda =
                new List<Contato>();
        }

        public bool adicionar(
            Contato c)
        {
            if (this.pesquisar(c) != null)
            {
                return false;
            }

            this.agenda.Add(c);

            return true;
        }

        public Contato? pesquisar(
            Contato c)
        {
            foreach (Contato contato
                     in this.agenda)
            {
                if (contato.Equals(c))
                {
                    return contato;
                }
            }

            return null;
        }

        public bool alterar(
            Contato c)
        {
            Contato? encontrado =
                this.pesquisar(c);

            if (encontrado == null)
            {
                return false;
            }

            int posicao =
                this.agenda.IndexOf(
                    encontrado
                );

            this.agenda[posicao] = c;

            return true;
        }

        public bool remover(
            Contato c)
        {
            Contato? encontrado =
                this.pesquisar(c);

            if (encontrado == null)
            {
                return false;
            }

            this.agenda.Remove(
                encontrado
            );

            return true;
        }
    }
}