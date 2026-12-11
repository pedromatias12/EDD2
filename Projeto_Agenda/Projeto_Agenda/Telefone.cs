namespace Trabalho_Agenda_Forms
{
    internal class Telefone
    {
        private string tipo;
        private string numero;
        private bool principal;

        public string Tipo
        {
            get => tipo;
            set => tipo = value;
        }

        public string Numero
        {
            get => numero;
            set => numero = value;
        }

        public bool Principal
        {
            get => principal;
            set => principal = value;
        }

        public Telefone()
        {
            this.tipo = "";
            this.numero = "";
            this.principal = false;
        }

        public Telefone(
            string tipo,
            string numero,
            bool principal)
        {
            this.Tipo = tipo;
            this.Numero = numero;
            this.Principal = principal;
        }

        public override string ToString()
        {
            string texto =
                this.Tipo +
                " - " +
                this.Numero;

            if (this.Principal)
            {
                texto += " - Principal";
            }

            return texto;
        }
    }
}