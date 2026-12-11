namespace Trabalho_Vendedores
{
    internal class Venda
    {
        private int qtde;
        private double valor;

        public int Qtde
        {
            get => qtde;
            set => qtde = value;
        }

        public double Valor
        {
            get => valor;
            set => valor = value;
        }

        public Venda()
        {
            this.Qtde = 0;
            this.Valor = 0;
        }

        public Venda(int qtde, double valor)
        {
            this.Qtde = qtde;
            this.Valor = valor;
        }

        public double valorMedio()
        {
            if (this.Qtde == 0)
            {
                return 0;
            }

            return this.Valor / this.Qtde;
        }
    }
}