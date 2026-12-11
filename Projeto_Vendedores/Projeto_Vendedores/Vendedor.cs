namespace Trabalho_Vendedores
{
    internal class Vendedor
    {
        private int id;
        private string nome;
        private double percComissao;
        private Venda[] asVendas;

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

        public double PercComissao
        {
            get => percComissao;
            set => percComissao = value;
        }

        public Venda[] AsVendas
        {
            get => asVendas;
        }

        public Vendedor()
        {
            this.Id = 0;
            this.Nome = "";
            this.PercComissao = 0;

            this.asVendas =
                new Venda[31];
        }

        public Vendedor(
            int id,
            string nome,
            double percComissao)
        {
            this.Id = id;
            this.Nome = nome;
            this.PercComissao = percComissao;

            this.asVendas =
                new Venda[31];
        }

        public void registrarVenda(
            int dia,
            Venda venda)
        {
            if (dia >= 1 && dia <= 31)
            {
                this.asVendas[dia - 1] =
                    venda;
            }
        }

        public double valorVendas()
        {
            double total = 0;

            for (int i = 0;
                 i < this.asVendas.Length;
                 i++)
            {
                if (this.asVendas[i] != null)
                {
                    total +=
                        this.asVendas[i].Valor;
                }
            }

            return total;
        }

        public double valorComissao()
        {
            return
                this.valorVendas() *
                this.PercComissao /
                100;
        }

        public bool possuiVendas()
        {
            for (int i = 0;
                 i < this.asVendas.Length;
                 i++)
            {
                if (this.asVendas[i] != null)
                {
                    return true;
                }
            }

            return false;
        }
    }
}