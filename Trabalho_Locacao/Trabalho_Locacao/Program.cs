using System;
using System.Globalization;

namespace Trabalho_Locacao
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Locadora locadora =
                new Locadora();

            int opcao;

            do
            {
                Console.Clear();

                Console.WriteLine(
                    "===== SISTEMA DE LOCAÇÃO ====="
                );

                Console.WriteLine(
                    "0. Sair"
                );

                Console.WriteLine(
                    "1. Cadastrar tipo de equipamento"
                );

                Console.WriteLine(
                    "2. Consultar tipo de equipamento"
                );

                Console.WriteLine(
                    "3. Cadastrar equipamento"
                );

                Console.WriteLine(
                    "4. Registrar Contrato de Locação"
                );

                Console.WriteLine(
                    "5. Consultar Contratos de Locação"
                );

                Console.WriteLine(
                    "6. Liberar Contrato de Locação"
                );

                Console.WriteLine(
                    "7. Consultar Contratos de Locação liberados"
                );

                Console.WriteLine(
                    "8. Devolver equipamentos de Contrato de Locação liberado"
                );

                Console.WriteLine();

                Console.Write(
                    "Opção: "
                );

                opcao =
                    int.Parse(
                        Console.ReadLine() ?? "0"
                    );

                Console.WriteLine();

                switch (opcao)
                {
                    case 0:
                        Console.WriteLine(
                            "Programa encerrado."
                        );
                        break;

                    case 1:
                        cadastrarTipo(
                            locadora
                        );
                        break;

                    case 2:
                        consultarTipo(
                            locadora
                        );
                        break;

                    case 3:
                        cadastrarEquipamento(
                            locadora
                        );
                        break;

                    case 4:
                        registrarContrato(
                            locadora
                        );
                        break;

                    case 5:
                        consultarContratos(
                            locadora
                        );
                        break;

                    case 6:
                        liberarContrato(
                            locadora
                        );
                        break;

                    case 7:
                        consultarLiberados(
                            locadora
                        );
                        break;

                    case 8:
                        devolverEquipamentos(
                            locadora
                        );
                        break;

                    default:
                        Console.WriteLine(
                            "Opção inválida."
                        );
                        break;
                }

                if (opcao != 0)
                {
                    Console.WriteLine();

                    Console.WriteLine(
                        "Pressione ENTER para continuar..."
                    );

                    Console.ReadLine();
                }

            } while (opcao != 0);
        }

        static void cadastrarTipo(
            Locadora locadora)
        {
            Console.Write(
                "ID do tipo: "
            );

            int id =
                int.Parse(
                    Console.ReadLine() ?? "0"
                );

            if (locadora.buscarTipo(id) != null)
            {
                Console.WriteLine(
                    "Já existe um tipo de equipamento com esse ID."
                );

                return;
            }

            Console.Write(
                "Descrição: "
            );

            string descricao =
                Console.ReadLine() ?? "";

            Console.Write(
                "Valor da diária: R$ "
            );

            double valor =
                double.Parse(
                    Console.ReadLine() ?? "0"
                );

            TipoEquipamento tipo =
                new TipoEquipamento(
                    id,
                    descricao,
                    valor
                );

            locadora.adicionarTipo(
                tipo
            );

            Console.WriteLine(
                "Tipo de equipamento cadastrado com sucesso."
            );
        }

        static void consultarTipo(
            Locadora locadora)
        {
            Console.Write(
                "Informe o ID do tipo: "
            );

            int id =
                int.Parse(
                    Console.ReadLine() ?? "0"
                );

            TipoEquipamento? tipo =
                locadora.buscarTipo(id);

            if (tipo == null)
            {
                Console.WriteLine(
                    "Tipo de equipamento não encontrado."
                );

                return;
            }

            Console.WriteLine(
                "===== TIPO DE EQUIPAMENTO ====="
            );

            Console.WriteLine(
                "ID: " + tipo.Id
            );

            Console.WriteLine(
                "Descrição: " +
                tipo.Descricao
            );

            Console.WriteLine(
                "Valor da diária: " +
                tipo.ValorDiaria.ToString("C2")
            );

            Console.WriteLine(
                "Quantidade cadastrada: " +
                tipo.Equipamentos.Count
            );

            Console.WriteLine(
                "Quantidade disponível: " +
                tipo.quantidadeDisponivel()
            );

            Console.WriteLine();

            Console.WriteLine(
                "===== ITENS CADASTRADOS ====="
            );

            if (tipo.Equipamentos.Count == 0)
            {
                Console.WriteLine(
                    "Nenhum equipamento cadastrado."
                );

                return;
            }

            foreach (Equipamento equipamento
                     in tipo.Equipamentos)
            {
                Console.Write(
                    "Patrimônio: " +
                    equipamento.Patrimonio
                );

                if (equipamento.Avariado)
                {
                    Console.WriteLine(
                        " - AVARIADO"
                    );
                }
                else if (
                    tipo.estaDisponivel(
                        equipamento))
                {
                    Console.WriteLine(
                        " - DISPONÍVEL"
                    );
                }
                else
                {
                    Console.WriteLine(
                        " - LOCADO"
                    );
                }
            }
        }

        static void cadastrarEquipamento(
            Locadora locadora)
        {
            Console.Write(
                "Informe o ID do tipo de equipamento: "
            );

            int idTipo =
                int.Parse(
                    Console.ReadLine() ?? "0"
                );

            TipoEquipamento? tipo =
                locadora.buscarTipo(
                    idTipo
                );

            if (tipo == null)
            {
                Console.WriteLine(
                    "Tipo de equipamento não encontrado."
                );

                return;
            }

            Console.Write(
                "Número do patrimônio: "
            );

            int patrimonio =
                int.Parse(
                    Console.ReadLine() ?? "0"
                );

            if (locadora.patrimonioExiste(
                patrimonio))
            {
                Console.WriteLine(
                    "Já existe um equipamento com esse patrimônio."
                );

                return;
            }

            Console.Write(
                "Está avariado? (S/N): "
            );

            string resposta =
                Console.ReadLine() ?? "";

            bool avariado =
                resposta.ToUpper() == "S";

            Equipamento equipamento =
                new Equipamento(
                    patrimonio,
                    avariado,
                    tipo
                );

            tipo.adicionarEquipamento(
                equipamento
            );

            Console.WriteLine(
                "Equipamento cadastrado com sucesso."
            );
        }

        static void registrarContrato(
            Locadora locadora)
        {
            Console.Write(
                "Nome do cliente: "
            );

            string cliente =
                Console.ReadLine() ?? "";

            Console.Write(
                "Data de saída (dd/MM/yyyy): "
            );

            DateTime dataSaida =
                lerData();

            Console.Write(
                "Data de retorno (dd/MM/yyyy): "
            );

            DateTime dataRetorno =
                lerData();

            if (dataRetorno.Date <
                dataSaida.Date)
            {
                Console.WriteLine(
                    "A data de retorno não pode ser anterior à data de saída."
                );

                return;
            }

            Contrato contrato =
                locadora.criarContrato(
                    cliente,
                    dataSaida,
                    dataRetorno
                );

            string continuar;

            do
            {
                Console.WriteLine();

                Console.Write(
                    "ID do tipo de equipamento: "
                );

                int idTipo =
                    int.Parse(
                        Console.ReadLine() ?? "0"
                    );

                TipoEquipamento? tipo =
                    locadora.buscarTipo(
                        idTipo
                    );

                if (tipo == null)
                {
                    Console.WriteLine(
                        "Tipo de equipamento não encontrado."
                    );
                }
                else
                {
                    Console.Write(
                        "Quantidade: "
                    );

                    int quantidade =
                        int.Parse(
                            Console.ReadLine() ?? "0"
                        );

                    if (contrato.adicionarItem(
                        tipo,
                        quantidade))
                    {
                        Console.WriteLine(
                            "Item adicionado ao contrato."
                        );
                    }
                    else
                    {
                        Console.WriteLine(
                            "Quantidade inválida."
                        );
                    }
                }

                Console.Write(
                    "Adicionar outro tipo de equipamento? (S/N): "
                );

                continuar =
                    Console.ReadLine() ?? "";

            } while (
                continuar.ToUpper() == "S"
            );

            Console.WriteLine();

            Console.WriteLine(
                "Contrato registrado com sucesso."
            );

            Console.WriteLine(
                "Número do contrato: " +
                contrato.Id
            );
        }

        static void consultarContratos(
            Locadora locadora)
        {
            bool encontrou = false;

            Console.WriteLine(
                "===== CONTRATOS AGUARDANDO LIBERAÇÃO ====="
            );

            foreach (Contrato contrato
                     in locadora.Contratos)
            {
                if (!contrato.Liberado)
                {
                    encontrou = true;

                    mostrarContrato(
                        contrato,
                        false
                    );
                }
            }

            if (!encontrou)
            {
                Console.WriteLine(
                    "Nenhum contrato aguardando liberação."
                );
            }
        }

        static void liberarContrato(
            Locadora locadora)
        {
            Console.Write(
                "Informe o número do contrato: "
            );

            int id =
                int.Parse(
                    Console.ReadLine() ?? "0"
                );

            Contrato? contrato =
                locadora.buscarContrato(id);

            if (contrato == null)
            {
                Console.WriteLine(
                    "Contrato não encontrado."
                );

                return;
            }

            if (contrato.Liberado)
            {
                Console.WriteLine(
                    "O contrato já foi liberado."
                );

                return;
            }

            if (!contrato.podeLiberar())
            {
                Console.WriteLine(
                    "Não existem equipamentos disponíveis em quantidade suficiente."
                );

                return;
            }

            if (contrato.liberar())
            {
                Console.WriteLine(
                    "Contrato liberado com sucesso."
                );

                Console.WriteLine();

                Console.WriteLine(
                    "===== EQUIPAMENTOS LIBERADOS ====="
                );

                foreach (Equipamento equipamento
                         in contrato.ItensLiberados)
                {
                    Console.WriteLine(
                        equipamento.Tipo.Descricao +
                        " - Patrimônio: " +
                        equipamento.Patrimonio
                    );
                }
            }
        }

        static void consultarLiberados(
            Locadora locadora)
        {
            bool encontrou = false;

            Console.WriteLine(
                "===== CONTRATOS LIBERADOS ====="
            );

            foreach (Contrato contrato
                     in locadora.Contratos)
            {
                if (contrato.Liberado)
                {
                    encontrou = true;

                    mostrarContrato(
                        contrato,
                        true
                    );
                }
            }

            if (!encontrou)
            {
                Console.WriteLine(
                    "Nenhum contrato liberado."
                );
            }
        }

        static void devolverEquipamentos(
            Locadora locadora)
        {
            Console.Write(
                "Informe o número do contrato: "
            );

            int id =
                int.Parse(
                    Console.ReadLine() ?? "0"
                );

            Contrato? contrato =
                locadora.buscarContrato(id);

            if (contrato == null)
            {
                Console.WriteLine(
                    "Contrato não encontrado."
                );

                return;
            }

            if (!contrato.Liberado)
            {
                Console.WriteLine(
                    "O contrato ainda não foi liberado."
                );

                return;
            }

            if (contrato.ItensLiberados.Count == 0)
            {
                Console.WriteLine(
                    "Não existem equipamentos pendentes de devolução."
                );

                return;
            }

            Console.WriteLine();

            Console.WriteLine(
                "===== DEVOLUÇÃO DOS EQUIPAMENTOS ====="
            );

            while (
                contrato.ItensLiberados.Count > 0)
            {
                Equipamento equipamento =
                    contrato.ItensLiberados.Peek();

                Console.WriteLine();

                Console.WriteLine(
                    "Tipo: " +
                    equipamento.Tipo.Descricao
                );

                Console.WriteLine(
                    "Patrimônio: " +
                    equipamento.Patrimonio
                );

                Console.Write(
                    "O equipamento retornou avariado? (S/N): "
                );

                string resposta =
                    Console.ReadLine() ?? "";

                bool avariado =
                    resposta.ToUpper() == "S";

                Equipamento? devolvido =
                    contrato.devolverProximo(
                        avariado
                    );

                if (devolvido != null)
                {
                    if (devolvido.Avariado)
                    {
                        Console.WriteLine(
                            "Equipamento devolvido e marcado como AVARIADO."
                        );
                    }
                    else
                    {
                        Console.WriteLine(
                            "Equipamento devolvido e colocado no final da fila de disponibilidade."
                        );
                    }
                }
            }

            if (contrato.devolucaoConcluida())
            {
                double valor =
                    contrato.calcularValor();

                Console.WriteLine();

                Console.WriteLine(
                    "Todos os equipamentos foram devolvidos."
                );

                Console.WriteLine(
                    "Valor devido pela locação: " +
                    valor.ToString("C2")
                );

                locadora.removerContrato(
                    contrato
                );

                Console.WriteLine(
                    "Contrato encerrado e removido dos controles da empresa."
                );
            }
        }

        static void mostrarContrato(
            Contrato contrato,
            bool mostrarLiberados)
        {
            Console.WriteLine();

            Console.WriteLine(
                "Contrato: " +
                contrato.Id
            );

            Console.WriteLine(
                "Cliente: " +
                contrato.Cliente
            );

            Console.WriteLine(
                "Data de saída: " +
                contrato.DataSaida.ToString(
                    "dd/MM/yyyy"
                )
            );

            Console.WriteLine(
                "Data de retorno: " +
                contrato.DataRetorno.ToString(
                    "dd/MM/yyyy"
                )
            );

            Console.WriteLine(
                "Itens contratados:"
            );

            foreach (ItemContrato item
                     in contrato.ItensContratados)
            {
                Console.WriteLine(
                    item.Tipo.Id +
                    " - " +
                    item.Tipo.Descricao +
                    " - Quantidade: " +
                    item.Quantidade
                );
            }

            if (mostrarLiberados)
            {
                Console.WriteLine(
                    "Equipamentos liberados:"
                );

                foreach (Equipamento equipamento
                         in contrato.ItensLiberados)
                {
                    Console.WriteLine(
                        equipamento.Tipo.Descricao +
                        " - Patrimônio: " +
                        equipamento.Patrimonio
                    );
                }
            }

            Console.WriteLine(
                "-----------------------------"
            );
        }

        static DateTime lerData()
        {
            while (true)
            {
                string texto =
                    Console.ReadLine() ?? "";

                DateTime data;

                if (DateTime.TryParseExact(
                    texto,
                    "dd/MM/yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out data))
                {
                    return data;
                }

                Console.Write(
                    "Data inválida. Digite novamente (dd/MM/yyyy): "
                );
            }
        }
    }
}