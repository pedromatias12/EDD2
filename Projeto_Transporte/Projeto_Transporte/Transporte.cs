using System.Collections.Generic;

namespace Trabalho_Transporte
{
    internal class Transporte
    {
        private List<Veiculo> frota;
        private List<Garagem> garagens;
        private List<Viagem> viagens;
        private bool jornadaIniciada;

        public List<Veiculo> Frota
        {
            get => frota;
        }

        public List<Garagem> Garagens
        {
            get => garagens;
        }

        public List<Viagem> Viagens
        {
            get => viagens;
        }

        public bool JornadaIniciada
        {
            get => jornadaIniciada;
        }

        public Transporte(int capacidadeInicial)
        {
            this.frota = new List<Veiculo>();
            this.garagens = new List<Garagem>();
            this.viagens = new List<Viagem>();
            this.jornadaIniciada = false;

            this.garagens.Add(
                new Garagem(1, "Congonhas")
            );

            this.garagens.Add(
                new Garagem(2, "Guarulhos")
            );

            for (int i = 1; i <= 8; i++)
            {
                this.frota.Add(
                    new Veiculo(
                        i,
                        capacidadeInicial
                    )
                );
            }
        }

        public Veiculo? buscarVeiculo(int id)
        {
            foreach (Veiculo veiculo in this.frota)
            {
                if (veiculo.Id == id)
                {
                    return veiculo;
                }
            }

            return null;
        }

        public Garagem? buscarGaragem(int id)
        {
            foreach (Garagem garagem in this.garagens)
            {
                if (garagem.Id == id)
                {
                    return garagem;
                }
            }

            return null;
        }

        public bool adicionarVeiculo(
            Veiculo veiculo)
        {
            if (this.jornadaIniciada)
            {
                return false;
            }

            if (this.buscarVeiculo(
                veiculo.Id) != null)
            {
                return false;
            }

            this.frota.Add(veiculo);

            return true;
        }

        public bool adicionarGaragem(
            Garagem garagem)
        {
            if (this.jornadaIniciada)
            {
                return false;
            }

            if (this.buscarGaragem(
                garagem.Id) != null)
            {
                return false;
            }

            this.garagens.Add(garagem);

            return true;
        }

        public bool iniciarJornada()
        {
            if (this.jornadaIniciada)
            {
                return false;
            }

            if (this.garagens.Count == 0)
            {
                return false;
            }

            foreach (Garagem garagem in this.garagens)
            {
                garagem.limpar();
            }

            int posicaoGaragem = 0;

            foreach (Veiculo veiculo in this.frota)
            {
                this.garagens[
                    posicaoGaragem
                ].estacionar(veiculo);

                posicaoGaragem++;

                if (posicaoGaragem >=
                    this.garagens.Count)
                {
                    posicaoGaragem = 0;
                }
            }

            this.jornadaIniciada = true;

            return true;
        }

        public bool liberarViagem(
            Garagem origem,
            Garagem destino)
        {
            if (!this.jornadaIniciada)
            {
                return false;
            }

            if (origem.Id == destino.Id)
            {
                return false;
            }

            Veiculo? veiculo =
                origem.liberarVeiculo();

            if (veiculo == null)
            {
                return false;
            }

            int passageiros =
                veiculo.Capacidade;

            Viagem viagem =
                new Viagem(
                    origem,
                    destino,
                    veiculo,
                    passageiros
                );

            this.viagens.Add(viagem);

            veiculo.registrarPassageiros();

            destino.estacionar(veiculo);

            return true;
        }

        public List<Viagem> viagensPorRota(
            Garagem origem,
            Garagem destino)
        {
            List<Viagem> resultado =
                new List<Viagem>();

            foreach (Viagem viagem
                     in this.viagens)
            {
                if (viagem.Origem.Id ==
                        origem.Id &&
                    viagem.Destino.Id ==
                        destino.Id)
                {
                    resultado.Add(viagem);
                }
            }

            return resultado;
        }

        public int quantidadeViagens(
            Garagem origem,
            Garagem destino)
        {
            return this.viagensPorRota(
                origem,
                destino
            ).Count;
        }

        public int passageirosPorRota(
            Garagem origem,
            Garagem destino)
        {
            int total = 0;

            foreach (Viagem viagem
                     in this.viagensPorRota(
                         origem,
                         destino))
            {
                total += viagem.Passageiros;
            }

            return total;
        }

        public bool encerrarJornada()
        {
            if (!this.jornadaIniciada)
            {
                return false;
            }

            this.viagens.Clear();

            foreach (Veiculo veiculo
                     in this.frota)
            {
                veiculo.limparPassageiros();
            }

            this.jornadaIniciada = false;

            return true;
        }
    }
}