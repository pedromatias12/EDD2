using System.Collections.Generic;

namespace Trabalho_Transporte
{
    internal class Garagem
    {
        private int id;
        private string nome;
        private Stack<Veiculo> veiculos;

        public int Id
        {
            get => id;
            set => id = value;
        }

        public string Nome
        {
            get => nome;
            set => nome = value;
        }

        public Stack<Veiculo> Veiculos
        {
            get => veiculos;
        }

        public Garagem(int id, string nome)
        {
            this.id = id;
            this.nome = nome;
            this.veiculos = new Stack<Veiculo>();
        }

        public void estacionar(Veiculo veiculo)
        {
            this.veiculos.Push(veiculo);
        }

        public Veiculo? liberarVeiculo()
        {
            if (this.veiculos.Count == 0)
            {
                return null;
            }

            return this.veiculos.Pop();
        }

        public int quantidadeVeiculos()
        {
            return this.veiculos.Count;
        }

        public int potencialTransporte()
        {
            int total = 0;

            foreach (Veiculo veiculo in this.veiculos)
            {
                total += veiculo.Capacidade;
            }

            return total;
        }

        public void limpar()
        {
            this.veiculos.Clear();
        }
    }
}