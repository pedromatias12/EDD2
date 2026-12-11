using System;
using System.Collections.Generic;

namespace Trabalho_Agenda_Forms
{
    internal class Contato
    {
        private string email;
        private string nome;
        private Data dtNasc;
        private List<Telefone> telefones;

        public string Email
        {
            get => email;
            set => email = value;
        }

        public string Nome
        {
            get => nome;
            set => nome = value;
        }

        public Data DtNasc
        {
            get => dtNasc;
            set => dtNasc = value;
        }

        public List<Telefone> Telefones
        {
            get => telefones;
        }

        public Contato()
        {
            this.email = "";
            this.nome = "";
            this.dtNasc = new Data();
            this.telefones =
                new List<Telefone>();
        }

        public Contato(
            string email,
            string nome,
            Data dtNasc)
        {
            this.Email = email;
            this.Nome = nome;
            this.DtNasc = dtNasc;

            this.telefones =
                new List<Telefone>();
        }

        public int getIdade()
        {
            DateTime nascimento =
                new DateTime(
                    this.DtNasc.Ano,
                    this.DtNasc.Mes,
                    this.DtNasc.Dia
                );

            DateTime hoje =
                DateTime.Today;

            int idade =
                hoje.Year -
                nascimento.Year;

            if (hoje <
                nascimento.AddYears(idade))
            {
                idade--;
            }

            return idade;
        }

        public void adicionarTelefone(
            Telefone t)
        {
            this.telefones.Add(t);
        }

        public string getTelefonePrincipal()
        {
            foreach (Telefone telefone
                     in this.telefones)
            {
                if (telefone.Principal)
                {
                    return telefone.Numero;
                }
            }

            return "";
        }

        public override string ToString()
        {
            return
                this.Nome +
                " | " +
                this.Email +
                " | Nascimento: " +
                this.DtNasc.ToString() +
                " | Idade: " +
                this.getIdade() +
                " | Principal: " +
                this.getTelefonePrincipal();
        }

        public override bool Equals(
            object? obj)
        {
            if (obj == null)
            {
                return false;
            }

            if (!(obj is Contato))
            {
                return false;
            }

            Contato outro =
                (Contato)obj;

            return
                this.Email.ToLower() ==
                outro.Email.ToLower();
        }

        public override int GetHashCode()
        {
            return
                this.Email.ToLower()
                .GetHashCode();
        }
    }
}