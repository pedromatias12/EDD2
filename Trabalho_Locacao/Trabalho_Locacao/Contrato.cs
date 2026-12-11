using System;
using System.Collections.Generic;

namespace Trabalho_Locacao
{
    internal class Contrato
    {
        private int id;
        private string cliente;
        private DateTime dataSaida;
        private DateTime dataRetorno;
        private List<ItemContrato> itensContratados;
        private Stack<Equipamento> itensLiberados;
        private bool liberado;

        public int Id
        {
            get => id;
            set => id = value;
        }

        public string Cliente
        {
            get => cliente;
            set => cliente = value;
        }

        public DateTime DataSaida
        {
            get => dataSaida;
            set => dataSaida = value;
        }

        public DateTime DataRetorno
        {
            get => dataRetorno;
            set => dataRetorno = value;
        }

        public List<ItemContrato> ItensContratados
        {
            get => itensContratados;
        }

        public Stack<Equipamento> ItensLiberados
        {
            get => itensLiberados;
        }

        public bool Liberado
        {
            get => liberado;
        }

        public Contrato(
            int id,
            string cliente,
            DateTime dataSaida,
            DateTime dataRetorno)
        {
            this.Id = id;
            this.Cliente = cliente;
            this.DataSaida = dataSaida;
            this.DataRetorno = dataRetorno;

            this.itensContratados =
                new List<ItemContrato>();

            this.itensLiberados =
                new Stack<Equipamento>();

            this.liberado = false;
        }

        public bool adicionarItem(
            TipoEquipamento tipo,
            int quantidade)
        {
            if (quantidade <= 0)
            {
                return false;
            }

            foreach (ItemContrato item
                     in this.itensContratados)
            {
                if (item.Tipo.Id == tipo.Id)
                {
                    item.Quantidade += quantidade;
                    return true;
                }
            }

            this.itensContratados.Add(
                new ItemContrato(
                    tipo,
                    quantidade
                )
            );

            return true;
        }

        public bool podeLiberar()
        {
            if (this.liberado)
            {
                return false;
            }

            if (this.itensContratados.Count == 0)
            {
                return false;
            }

            foreach (ItemContrato item
                     in this.itensContratados)
            {
                if (item.Tipo.quantidadeDisponivel()
                    < item.Quantidade)
                {
                    return false;
                }
            }

            return true;
        }

        public bool liberar()
        {
            if (!this.podeLiberar())
            {
                return false;
            }

            foreach (ItemContrato item
                     in this.itensContratados)
            {
                for (int i = 0;
                     i < item.Quantidade;
                     i++)
                {
                    Equipamento? equipamento =
                        item.Tipo.retirarEquipamento();

                    if (equipamento != null)
                    {
                        this.itensLiberados.Push(
                            equipamento
                        );
                    }
                }
            }

            this.liberado = true;

            return true;
        }

        public Equipamento? devolverProximo(
            bool avariado)
        {
            if (!this.liberado)
            {
                return null;
            }

            if (this.itensLiberados.Count == 0)
            {
                return null;
            }

            Equipamento equipamento =
                this.itensLiberados.Pop();

            equipamento.Avariado =
                avariado;

            equipamento.Tipo.devolverEquipamento(
                equipamento
            );

            return equipamento;
        }

        public bool devolucaoConcluida()
        {
            return this.liberado &&
                   this.itensLiberados.Count == 0;
        }

        public double calcularValor()
        {
            int dias =
                (this.DataRetorno.Date -
                 this.DataSaida.Date).Days;

            if (dias < 1)
            {
                dias = 1;
            }

            double total = 0;

            foreach (ItemContrato item
                     in this.itensContratados)
            {
                total +=
                    item.Tipo.ValorDiaria *
                    item.Quantidade *
                    dias;
            }

            return total;
        }
    }
}