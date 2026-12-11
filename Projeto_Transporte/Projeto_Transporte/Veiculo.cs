namespace Trabalho_Transporte
{
    internal class Veiculo
    {
        private int id;
        private int capacidade;
        private int passageirosTransportados;

        public int Id
        {
            get => id;
            set => id = value;
        }

        public int Capacidade
        {
            get => capacidade;
            set => capacidade = value;
        }

        public int PassageirosTransportados
        {
            get => passageirosTransportados;
        }

        public Veiculo(int id, int capacidade)
        {
            this.Id = id;
            this.Capacidade = capacidade;
            this.passageirosTransportados = 0;
        }

        public void registrarPassageiros()
        {
            this.passageirosTransportados += this.Capacidade;
        }

        public void limparPassageiros()
        {
            this.passageirosTransportados = 0;
        }

        public override string ToString()
        {
            return "Van " + this.Id +
                   " - Capacidade: " +
                   this.Capacidade;
        }
    }
}