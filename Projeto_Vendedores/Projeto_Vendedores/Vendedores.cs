namespace Trabalho_Vendedores
{
    internal class Vendedores
    {
        private Vendedor[] osVendedores;
        private int max;
        private int qtde;

        public Vendedor[] OsVendedores
        {
            get => osVendedores;
        }

        public int Max
        {
            get => max;
        }

        public int Qtde
        {
            get => qtde;
        }

        public Vendedores()
        {
            this.max = 10;
            this.qtde = 0;

            this.osVendedores =
                new Vendedor[this.max];
        }

        public bool addVendedor(
            Vendedor v)
        {
            if (this.qtde >= this.max)
            {
                return false;
            }

            if (this.searchVendedor(v) != null)
            {
                return false;
            }

            this.osVendedores[this.qtde] =
                v;

            this.qtde++;

            return true;
        }

        public bool delVendedor(
            Vendedor v)
        {
            Vendedor? encontrado =
                this.searchVendedor(v);

            if (encontrado == null)
            {
                return false;
            }

            if (encontrado.possuiVendas())
            {
                return false;
            }

            int posicao = -1;

            for (int i = 0;
                 i < this.qtde;
                 i++)
            {
                if (this.osVendedores[i].Id ==
                    encontrado.Id)
                {
                    posicao = i;
                    break;
                }
            }

            if (posicao == -1)
            {
                return false;
            }

            for (int i = posicao;
                 i < this.qtde - 1;
                 i++)
            {
                this.osVendedores[i] =
                    this.osVendedores[i + 1];
            }

            this.qtde--;

            this.osVendedores[this.qtde] =
                null!;

            return true;
        }

        public Vendedor? searchVendedor(
            Vendedor v)
        {
            for (int i = 0;
                 i < this.qtde;
                 i++)
            {
                if (this.osVendedores[i].Id ==
                    v.Id)
                {
                    return
                        this.osVendedores[i];
                }
            }

            return null;
        }

        public double valorVendas()
        {
            double total = 0;

            for (int i = 0;
                 i < this.qtde;
                 i++)
            {
                total +=
                    this.osVendedores[i]
                    .valorVendas();
            }

            return total;
        }

        public double valorComissao()
        {
            double total = 0;

            for (int i = 0;
                 i < this.qtde;
                 i++)
            {
                total +=
                    this.osVendedores[i]
                    .valorComissao();
            }

            return total;
        }
    }
}