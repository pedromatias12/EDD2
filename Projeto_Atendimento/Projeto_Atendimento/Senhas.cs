using System.Collections.Generic;

namespace Trabalho_Atendimento
{
    internal class Senhas
    {
        private int proximoAtendimento;
        private Queue<Senha> filaSenhas;

        public int ProximoAtendimento
        {
            get => proximoAtendimento;
        }

        public Queue<Senha> FilaSenhas
        {
            get => filaSenhas;
        }

        public Senhas()
        {
            this.proximoAtendimento = 1;
            this.filaSenhas = new Queue<Senha>();
        }

        public void gerar()
        {
            Senha senha =
                new Senha(
                    this.proximoAtendimento
                );

            this.filaSenhas.Enqueue(
                senha
            );

            this.proximoAtendimento++;
        }
    }
}