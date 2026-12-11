namespace Trabalho_Locacao
{
    internal class ItemContrato
    {
        private TipoEquipamento tipo;
        private int quantidade;

        public TipoEquipamento Tipo
        {
            get => tipo;
            set => tipo = value;
        }

        public int Quantidade
        {
            get => quantidade;
            set => quantidade = value;
        }

        public ItemContrato(
            TipoEquipamento tipo,
            int quantidade)
        {
            this.Tipo = tipo;
            this.Quantidade = quantidade;
        }
    }
}