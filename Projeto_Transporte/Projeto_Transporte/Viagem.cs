using System;

namespace Trabalho_Transporte
{
    internal class Viagem
    {
        private Garagem origem;
        private Garagem destino;
        private Veiculo veiculo;
        private int passageiros;
        private DateTime dataHora;

        public Garagem Origem
        {
            get => origem;
            set => origem = value;
        }

        public Garagem Destino
        {
            get => destino;
            set => destino = value;
        }

        public Veiculo Veiculo
        {
            get => veiculo;
            set => veiculo = value;
        }

        public int Passageiros
        {
            get => passageiros;
            set => passageiros = value;
        }

        public DateTime DataHora
        {
            get => dataHora;
            set => dataHora = value;
        }

        public Viagem(
            Garagem origem,
            Garagem destino,
            Veiculo veiculo,
            int passageiros)
        {
            this.origem = origem;
            this.destino = destino;
            this.veiculo = veiculo;
            this.passageiros = passageiros;
            this.dataHora = DateTime.Now;
        }
    }
}