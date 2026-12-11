using System.Collections.Generic;

namespace Trabalho_Locacao
{
    internal class TipoEquipamento
    {
        private int id;
        private string descricao;
        private double valorDiaria;
        private List<Equipamento> equipamentos;
        private Queue<Equipamento> disponiveis;

        public int Id
        {
            get => id;
            set => id = value;
        }

        public string Descricao
        {
            get => descricao;
            set => descricao = value;
        }

        public double ValorDiaria
        {
            get => valorDiaria;
            set => valorDiaria = value;
        }

        public List<Equipamento> Equipamentos
        {
            get => equipamentos;
        }

        public Queue<Equipamento> Disponiveis
        {
            get => disponiveis;
        }

        public TipoEquipamento(
            int id,
            string descricao,
            double valorDiaria)
        {
            this.Id = id;
            this.Descricao = descricao;
            this.ValorDiaria = valorDiaria;

            this.equipamentos =
                new List<Equipamento>();

            this.disponiveis =
                new Queue<Equipamento>();
        }

        public bool adicionarEquipamento(
            Equipamento equipamento)
        {
            foreach (Equipamento e
                     in this.equipamentos)
            {
                if (e.Patrimonio ==
                    equipamento.Patrimonio)
                {
                    return false;
                }
            }

            this.equipamentos.Add(
                equipamento
            );

            if (!equipamento.Avariado)
            {
                this.disponiveis.Enqueue(
                    equipamento
                );
            }

            return true;
        }

        public int quantidadeDisponivel()
        {
            return this.disponiveis.Count;
        }

        public Equipamento? retirarEquipamento()
        {
            if (this.disponiveis.Count == 0)
            {
                return null;
            }

            return this.disponiveis.Dequeue();
        }

        public void devolverEquipamento(
            Equipamento equipamento)
        {
            if (!equipamento.Avariado)
            {
                this.disponiveis.Enqueue(
                    equipamento
                );
            }
        }

        public bool estaDisponivel(
            Equipamento equipamento)
        {
            return this.disponiveis.Contains(
                equipamento
            );
        }
    }
}