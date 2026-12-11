using System;
using System.Collections.Generic;

namespace Trabalho_Locacao
{
    internal class Locadora
    {
        private List<TipoEquipamento> tipos;
        private List<Contrato> contratos;
        private int proximoContrato;

        public List<TipoEquipamento> Tipos
        {
            get => tipos;
        }

        public List<Contrato> Contratos
        {
            get => contratos;
        }

        public Locadora()
        {
            this.tipos =
                new List<TipoEquipamento>();

            this.contratos =
                new List<Contrato>();

            this.proximoContrato = 1;
        }

        public bool adicionarTipo(
            TipoEquipamento tipo)
        {
            if (this.buscarTipo(
                tipo.Id) != null)
            {
                return false;
            }

            this.tipos.Add(tipo);

            return true;
        }

        public TipoEquipamento? buscarTipo(
            int id)
        {
            foreach (TipoEquipamento tipo
                     in this.tipos)
            {
                if (tipo.Id == id)
                {
                    return tipo;
                }
            }

            return null;
        }

        public bool patrimonioExiste(
            int patrimonio)
        {
            foreach (TipoEquipamento tipo
                     in this.tipos)
            {
                foreach (Equipamento equipamento
                         in tipo.Equipamentos)
                {
                    if (equipamento.Patrimonio ==
                        patrimonio)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public Contrato criarContrato(
            string cliente,
            DateTime dataSaida,
            DateTime dataRetorno)
        {
            Contrato contrato =
                new Contrato(
                    this.proximoContrato,
                    cliente,
                    dataSaida,
                    dataRetorno
                );

            this.proximoContrato++;

            this.contratos.Add(
                contrato
            );

            return contrato;
        }

        public Contrato? buscarContrato(
            int id)
        {
            foreach (Contrato contrato
                     in this.contratos)
            {
                if (contrato.Id == id)
                {
                    return contrato;
                }
            }

            return null;
        }

        public void removerContrato(
            Contrato contrato)
        {
            this.contratos.Remove(
                contrato
            );
        }
    }
}