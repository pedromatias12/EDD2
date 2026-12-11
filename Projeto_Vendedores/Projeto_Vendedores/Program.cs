using System;

namespace Trabalho_Vendedores
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Vendedores vendedores =
                new Vendedores();

            int opcao;

            do
            {
                Console.Clear();

                Console.WriteLine(
                    "===== CONTROLE DE VENDEDORES ====="
                );

                Console.WriteLine(
                    "0. Sair"
                );

                Console.WriteLine(
                    "1. Cadastrar vendedor"
                );

                Console.WriteLine(
                    "2. Consultar vendedor"
                );

                Console.WriteLine(
                    "3. Excluir vendedor"
                );

                Console.WriteLine(
                    "4. Registrar venda"
                );

                Console.WriteLine(
                    "5. Listar vendedores"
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
                        cadastrarVendedor(
                            vendedores
                        );
                        break;

                    case 2:
                        consultarVendedor(
                            vendedores
                        );
                        break;

                    case 3:
                        excluirVendedor(
                            vendedores
                        );
                        break;

                    case 4:
                        registrarVenda(
                            vendedores
                        );
                        break;

                    case 5:
                        listarVendedores(
                            vendedores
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

        static void cadastrarVendedor(
            Vendedores vendedores)
        {
            if (vendedores.Qtde >=
                vendedores.Max)
            {
                Console.WriteLine(
                    "Limite máximo de 10 vendedores atingido."
                );

                return;
            }

            Console.Write(
                "ID do vendedor: "
            );

            int id =
                int.Parse(
                    Console.ReadLine() ?? "0"
                );

            Vendedor pesquisa =
                new Vendedor(
                    id,
                    "",
                    0
                );

            if (vendedores.searchVendedor(
                pesquisa) != null)
            {
                Console.WriteLine(
                    "Já existe um vendedor com esse ID."
                );

                return;
            }

            Console.Write(
                "Nome: "
            );

            string nome =
                Console.ReadLine() ?? "";

            Console.Write(
                "Percentual de comissão: "
            );

            double comissao =
                double.Parse(
                    Console.ReadLine() ?? "0"
                );

            Vendedor vendedor =
                new Vendedor(
                    id,
                    nome,
                    comissao
                );

            if (vendedores.addVendedor(
                vendedor))
            {
                Console.WriteLine(
                    "Vendedor cadastrado com sucesso."
                );
            }
            else
            {
                Console.WriteLine(
                    "Não foi possível cadastrar o vendedor."
                );
            }
        }

        static void consultarVendedor(
            Vendedores vendedores)
        {
            Vendedor? vendedor =
                procurarVendedor(
                    vendedores
                );

            if (vendedor == null)
            {
                Console.WriteLine(
                    "Vendedor não encontrado."
                );

                return;
            }

            Console.WriteLine(
                "===== VENDEDOR ====="
            );

            Console.WriteLine(
                "ID: " +
                vendedor.Id
            );

            Console.WriteLine(
                "Nome: " +
                vendedor.Nome
            );

            Console.WriteLine(
                "Total das vendas: " +
                vendedor.valorVendas()
                .ToString("C2")
            );

            Console.WriteLine(
                "Comissão devida: " +
                vendedor.valorComissao()
                .ToString("C2")
            );

            Console.WriteLine();

            Console.WriteLine(
                "===== MÉDIA DAS VENDAS DIÁRIAS ====="
            );

            bool encontrouVenda = false;

            for (int i = 0;
                 i < vendedor.AsVendas.Length;
                 i++)
            {
                Venda? venda =
                    vendedor.AsVendas[i];

                if (venda != null)
                {
                    encontrouVenda = true;

                    Console.WriteLine(
                        "Dia " +
                        (i + 1) +
                        ":"
                    );

                    Console.WriteLine(
                        "Quantidade: " +
                        venda.Qtde
                    );

                    Console.WriteLine(
                        "Valor total: " +
                        venda.Valor.ToString("C2")
                    );

                    Console.WriteLine(
                        "Valor médio: " +
                        venda.valorMedio()
                        .ToString("C2")
                    );

                    Console.WriteLine(
                        "--------------------------"
                    );
                }
            }

            if (!encontrouVenda)
            {
                Console.WriteLine(
                    "Nenhuma venda registrada."
                );
            }
        }

        static void excluirVendedor(
            Vendedores vendedores)
        {
            Vendedor? vendedor =
                procurarVendedor(
                    vendedores
                );

            if (vendedor == null)
            {
                Console.WriteLine(
                    "Vendedor não encontrado."
                );

                return;
            }

            if (vendedor.possuiVendas())
            {
                Console.WriteLine(
                    "O vendedor não pode ser excluído porque possui vendas registradas."
                );

                return;
            }

            if (vendedores.delVendedor(
                vendedor))
            {
                Console.WriteLine(
                    "Vendedor excluído com sucesso."
                );
            }
            else
            {
                Console.WriteLine(
                    "Não foi possível excluir o vendedor."
                );
            }
        }

        static void registrarVenda(
            Vendedores vendedores)
        {
            Vendedor? vendedor =
                procurarVendedor(
                    vendedores
                );

            if (vendedor == null)
            {
                Console.WriteLine(
                    "Vendedor não encontrado."
                );

                return;
            }

            Console.Write(
                "Dia da venda (1 a 31): "
            );

            int dia =
                int.Parse(
                    Console.ReadLine() ?? "0"
                );

            if (dia < 1 ||
                dia > 31)
            {
                Console.WriteLine(
                    "Dia inválido."
                );

                return;
            }

            Console.Write(
                "Quantidade de vendas: "
            );

            int quantidade =
                int.Parse(
                    Console.ReadLine() ?? "0"
                );

            Console.Write(
                "Valor total das vendas: R$ "
            );

            double valor =
                double.Parse(
                    Console.ReadLine() ?? "0"
                );

            Venda venda =
                new Venda(
                    quantidade,
                    valor
                );

            vendedor.registrarVenda(
                dia,
                venda
            );

            Console.WriteLine(
                "Venda registrada com sucesso."
            );
        }

        static void listarVendedores(
            Vendedores vendedores)
        {
            if (vendedores.Qtde == 0)
            {
                Console.WriteLine(
                    "Nenhum vendedor cadastrado."
                );

                return;
            }

            Console.WriteLine(
                "===== VENDEDORES ====="
            );

            for (int i = 0;
                 i < vendedores.Qtde;
                 i++)
            {
                Vendedor vendedor =
                    vendedores.OsVendedores[i];

                Console.WriteLine();

                Console.WriteLine(
                    "ID: " +
                    vendedor.Id
                );

                Console.WriteLine(
                    "Nome: " +
                    vendedor.Nome
                );

                Console.WriteLine(
                    "Valor das vendas: " +
                    vendedor.valorVendas()
                    .ToString("C2")
                );

                Console.WriteLine(
                    "Comissão: " +
                    vendedor.valorComissao()
                    .ToString("C2")
                );

                Console.WriteLine(
                    "--------------------------"
                );
            }

            Console.WriteLine();

            Console.WriteLine(
                "===== TOTAIS ====="
            );

            Console.WriteLine(
                "Total de vendas: " +
                vendedores.valorVendas()
                .ToString("C2")
            );

            Console.WriteLine(
                "Total de comissões: " +
                vendedores.valorComissao()
                .ToString("C2")
            );
        }

        static Vendedor? procurarVendedor(
            Vendedores vendedores)
        {
            Console.Write(
                "Informe o ID do vendedor: "
            );

            int id =
                int.Parse(
                    Console.ReadLine() ?? "0"
                );

            Vendedor pesquisa =
                new Vendedor(
                    id,
                    "",
                    0
                );

            return vendedores.searchVendedor(
                pesquisa
            );
        }
    }
}