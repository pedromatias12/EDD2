using System;
using System.Collections.Generic;

namespace Trabalho_Atendimento
{
    internal class Guiche
    {
        private int id;
        private Queue<Senha> atendimentos;

        public int Id
        {
            get => id;
            set => id = value;
        }

        public Queue<Senha> Atendimentos
        {
            get => atendimentos;
        }

        public Guiche()
        {
            this.Id = 0;

            this.atendimentos =
                new Queue<Senha>();
        }

        public Guiche(int id)
        {
            this.Id = id;

            this.atendimentos =
                new Queue<Senha>();
        }

        public bool chamar(
            Queue<Senha> filaSenhas)
        {
            if (filaSenhas.Count == 0)
            {
                return false;
            }

            Senha senha =
                filaSenhas.Dequeue();

            senha.DataAtend =
                DateTime.Now;

            senha.HoraAtend =
                DateTime.Now;

            this.atendimentos.Enqueue(
                senha
            );

            return true;
        }
    }
}