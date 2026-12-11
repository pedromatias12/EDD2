namespace Trabalho_Locacao
{
    internal class Equipamento
    {
        private int patrimonio;
        private bool avariado;
        private TipoEquipamento tipo;

        public int Patrimonio
        {
            get => patrimonio;
            set => patrimonio = value;
        }

        public bool Avariado
        {
            get => avariado;
            set => avariado = value;
        }

        public TipoEquipamento Tipo
        {
            get => tipo;
            set => tipo = value;
        }

        public Equipamento(
            int patrimonio,
            bool avariado,
            TipoEquipamento tipo)
        {
            this.Patrimonio = patrimonio;
            this.Avariado = avariado;
            this.Tipo = tipo;
        }

        public override string ToString()
        {
            string situacao;

            if (this.Avariado)
            {
                situacao = "Avariado";
            }
            else
            {
                situacao = "OK";
            }

            return this.Patrimonio +
                   " - " +
                   situacao;
        }
    }
}