using System;

namespace Trabalho_Atendimento
{
    internal class Senha
    {
        private int id;
        private DateTime dataGerac;
        private DateTime horaGerac;
        private DateTime dataAtend;
        private DateTime horaAtend;

        public int Id
        {
            get => id;
            set => id = value;
        }

        public DateTime DataGerac
        {
            get => dataGerac;
            set => dataGerac = value;
        }

        public DateTime HoraGerac
        {
            get => horaGerac;
            set => horaGerac = value;
        }

        public DateTime DataAtend
        {
            get => dataAtend;
            set => dataAtend = value;
        }

        public DateTime HoraAtend
        {
            get => horaAtend;
            set => horaAtend = value;
        }

        public Senha(int id)
        {
            this.Id = id;
            this.DataGerac = DateTime.Now;
            this.HoraGerac = DateTime.Now;

            this.DataAtend = DateTime.MinValue;
            this.HoraAtend = DateTime.MinValue;
        }

        public string dadosParciais()
        {
            return this.Id +
                   " - " +
                   this.DataGerac.ToString("dd/MM/yyyy") +
                   " - " +
                   this.HoraGerac.ToString("HH:mm:ss");
        }

        public string dadosCompletos()
        {
            return this.Id +
                   " - " +
                   this.DataGerac.ToString("dd/MM/yyyy") +
                   " - " +
                   this.HoraGerac.ToString("HH:mm:ss") +
                   " - " +
                   this.DataAtend.ToString("dd/MM/yyyy") +
                   " - " +
                   this.HoraAtend.ToString("HH:mm:ss");
        }
    }
}