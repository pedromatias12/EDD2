using System;
using System.Collections.Generic;

namespace Trabalho_Transporte
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write(
                "Informe a capacidade de passageiros das vans: "
            );

            int capacidade =
                int.Parse(
                    Console.ReadLine() ?? "0"
                );

            Transporte transporte =
                new Transporte(capacidade);

            int opcao;

            do
            {
                Console.Clear();

                Console.WriteLine(
                    "===== EMPRESA DE FRETAMENTO ====="
                );

                Console.WriteLine(
                    "0. Finalizar"
                );

                Console.WriteLine(
                    "1. Cadastrar veículo"
                );

                Console.WriteLine(
                    "2. Cadastrar garagem"
                );

                Console.WriteLine(
                    "3. Iniciar jornada"
                );

                Console.WriteLine(
                    "4. Encerrar jornada"
                );

                Console.WriteLine(
                    "5. Liberar viagem"
                );

                Console.WriteLine(
                    "6. Listar veículos em garagem"
                );

                Console.WriteLine(
                    "7. Quantidade de viagens por rota"
                );

                Console.WriteLine(
                    "8. Listar viagens por rota"
                );

                Console.WriteLine(
                    "9. Quantidade de passageiros por rota"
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
                            "Programa finalizado."
                        );
                        break;

                    case 1:
                        cadastrarVeiculo(
                            transporte
                        );
                        break;

                    case 2:
                        cadastrarGaragem(
                            transporte
                        );
                        break;

                    case 3:
                        iniciarJornada(
                            transporte
                        );
                        break;

                    case 4:
                        encerrarJornada(
                            transporte
                        );
                        break;

                    case 5:
                        liberarViagem(
                            transporte
                        );
                        break;

                    case 6:
                        listarVeiculos(
                            transporte
                        );
                        break;

                    case 7:
                        quantidadeViagens(
                            transporte
                        );
                        break;

                    case 8:
                        listarViagens(
                            transporte
                        );
                        break;

                    case 9:
                        passageirosRota(
                            transporte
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

        static void cadastrarVeiculo(
            Transporte transporte)
        {
            if (transporte.JornadaIniciada)
            {
                Console.WriteLine(
                    "Não é possível cadastrar veículos durante a jornada."
                );

                return;
            }

            Console.Write(
                "Número do veículo: "
            );

            int id =
                int.Parse(
                    Console.ReadLine() ?? "0"
                );

            Console.Write(
                "Capacidade de passageiros: "
            );

            int capacidade =
                int.Parse(
                    Console.ReadLine() ?? "0"
                );

            Veiculo veiculo =
                new Veiculo(
                    id,
                    capacidade
                );

            if (transporte.adicionarVeiculo(
                veiculo))
            {
                Console.WriteLine(
                    "Veículo cadastrado com sucesso."
                );
            }
            else
            {
                Console.WriteLine(
                    "Não foi possível cadastrar o veículo."
                );
            }
        }

        static void cadastrarGaragem(
            Transporte transporte)
        {
            if (transporte.JornadaIniciada)
            {
                Console.WriteLine(
                    "Não é possível cadastrar garagens durante a jornada."
                );

                return;
            }

            Console.Write(
                "ID da garagem: "
            );

            int id =
                int.Parse(
                    Console.ReadLine() ?? "0"
                );

            Console.Write(
                "Nome da garagem: "
            );

            string nome =
                Console.ReadLine() ?? "";

            Garagem novaGaragem =
                new Garagem(
                    id,
                    nome
                );

            if (transporte.adicionarGaragem(
                novaGaragem))
            {
                Console.WriteLine(
                    "Garagem cadastrada com sucesso."
                );
            }
            else
            {
                Console.WriteLine(
                    "Não foi possível cadastrar a garagem."
                );
            }
        }

        static void iniciarJornada(
            Transporte transporte)
        {
            if (transporte.iniciarJornada())
            {
                Console.WriteLine(
                    "Jornada iniciada com sucesso."
                );

                Console.WriteLine();

                foreach (Garagem g
                         in transporte.Garagens)
                {
                    Console.WriteLine(
                        g.Id +
                        " - " +
                        g.Nome +
                        ": " +
                        g.quantidadeVeiculos() +
                        " veículo(s)"
                    );
                }
            }
            else
            {
                Console.WriteLine(
                    "Não foi possível iniciar a jornada."
                );
            }
        }

        static void encerrarJornada(
            Transporte transporte)
        {
            if (!transporte.JornadaIniciada)
            {
                Console.WriteLine(
                    "A jornada não foi iniciada."
                );

                return;
            }

            Console.WriteLine(
                "===== RESUMO DA JORNADA ====="
            );

            foreach (Veiculo veiculo
                     in transporte.Frota)
            {
                Console.WriteLine(
                    "Veículo " +
                    veiculo.Id +
                    " - Passageiros transportados: " +
                    veiculo.PassageirosTransportados
                );
            }

            transporte.encerrarJornada();

            Console.WriteLine();

            Console.WriteLine(
                "Jornada encerrada e ocorrências de viagens limpas."
            );
        }

        static void liberarViagem(
            Transporte transporte)
        {
            if (!transporte.JornadaIniciada)
            {
                Console.WriteLine(
                    "A jornada precisa ser iniciada primeiro."
                );

                return;
            }

            Garagem? origem =
                selecionarGaragem(
                    transporte,
                    "ID da garagem de origem: "
                );

            if (origem == null)
            {
                return;
            }

            Garagem? destino =
                selecionarGaragem(
                    transporte,
                    "ID da garagem de destino: "
                );

            if (destino == null)
            {
                return;
            }

            if (origem.Id == destino.Id)
            {
                Console.WriteLine(
                    "Origem e destino não podem ser iguais."
                );

                return;
            }

            if (origem.Veiculos.Count == 0)
            {
                Console.WriteLine(
                    "A garagem de origem está vazia."
                );

                Console.WriteLine(
                    "É necessário aguardar o retorno de um veículo."
                );

                return;
            }

            Veiculo proximo =
                origem.Veiculos.Peek();

            Console.WriteLine(
                "Próximo veículo: " +
                proximo.Id
            );

            Console.WriteLine(
                "Lotação: " +
                proximo.Capacidade +
                " passageiros"
            );

            if (transporte.liberarViagem(
                origem,
                destino))
            {
                Console.WriteLine(
                    "Viagem liberada com sucesso."
                );

                Console.WriteLine(
                    "Veículo " +
                    proximo.Id +
                    " estacionado em " +
                    destino.Nome +
                    "."
                );
            }
            else
            {
                Console.WriteLine(
                    "Não foi possível liberar a viagem."
                );
            }
        }

        static void listarVeiculos(
            Transporte transporte)
        {
            Garagem? garagemSelecionada =
                selecionarGaragem(
                    transporte,
                    "Informe o ID da garagem: "
                );

            if (garagemSelecionada == null)
            {
                return;
            }

            Console.WriteLine();

            Console.WriteLine(
                "===== " +
                garagemSelecionada.Nome.ToUpper() +
                " ====="
            );

            Console.WriteLine(
                "Quantidade de veículos: " +
                garagemSelecionada.quantidadeVeiculos()
            );

            Console.WriteLine(
                "Potencial de transporte: " +
                garagemSelecionada.potencialTransporte() +
                " passageiros"
            );

            Console.WriteLine();

            if (garagemSelecionada.Veiculos.Count == 0)
            {
                Console.WriteLine(
                    "Garagem vazia."
                );

                return;
            }

            Console.WriteLine(
                "Ordem de saída:"
            );

            foreach (Veiculo veiculo
                     in garagemSelecionada.Veiculos)
            {
                Console.WriteLine(
                    veiculo.ToString()
                );
            }
        }

        static void quantidadeViagens(
            Transporte transporte)
        {
            if (!obterRota(
                transporte,
                out Garagem? origem,
                out Garagem? destino))
            {
                return;
            }

            int quantidade =
                transporte.quantidadeViagens(
                    origem!,
                    destino!
                );

            Console.WriteLine(
                "Quantidade de viagens de " +
                origem!.Nome +
                " para " +
                destino!.Nome +
                ": " +
                quantidade
            );
        }

        static void listarViagens(
            Transporte transporte)
        {
            if (!obterRota(
                transporte,
                out Garagem? origem,
                out Garagem? destino))
            {
                return;
            }

            List<Viagem> viagens =
                transporte.viagensPorRota(
                    origem!,
                    destino!
                );

            if (viagens.Count == 0)
            {
                Console.WriteLine(
                    "Nenhuma viagem encontrada."
                );

                return;
            }

            Console.WriteLine(
                "===== VIAGENS ====="
            );

            foreach (Viagem viagem
                     in viagens)
            {
                Console.WriteLine();

                Console.WriteLine(
                    "Veículo: " +
                    viagem.Veiculo.Id
                );

                Console.WriteLine(
                    "Origem: " +
                    viagem.Origem.Nome
                );

                Console.WriteLine(
                    "Destino: " +
                    viagem.Destino.Nome
                );

                Console.WriteLine(
                    "Passageiros: " +
                    viagem.Passageiros
                );

                Console.WriteLine(
                    "Data/Hora: " +
                    viagem.DataHora.ToString(
                        "dd/MM/yyyy HH:mm:ss"
                    )
                );

                Console.WriteLine(
                    "-----------------------------"
                );
            }
        }

        static void passageirosRota(
            Transporte transporte)
        {
            if (!obterRota(
                transporte,
                out Garagem? origem,
                out Garagem? destino))
            {
                return;
            }

            int passageiros =
                transporte.passageirosPorRota(
                    origem!,
                    destino!
                );

            Console.WriteLine(
                "Passageiros transportados de " +
                origem!.Nome +
                " para " +
                destino!.Nome +
                ": " +
                passageiros
            );
        }

        static Garagem? selecionarGaragem(
            Transporte transporte,
            string mensagem)
        {
            Console.WriteLine(
                "Garagens:"
            );

            foreach (Garagem g
                     in transporte.Garagens)
            {
                Console.WriteLine(
                    g.Id +
                    " - " +
                    g.Nome
                );
            }

            Console.WriteLine();

            Console.Write(
                mensagem
            );

            int id =
                int.Parse(
                    Console.ReadLine() ?? "0"
                );

            Garagem? garagemEncontrada =
                transporte.buscarGaragem(id);

            if (garagemEncontrada == null)
            {
                Console.WriteLine(
                    "Garagem não encontrada."
                );
            }

            return garagemEncontrada;
        }

        static bool obterRota(
            Transporte transporte,
            out Garagem? origem,
            out Garagem? destino)
        {
            origem =
                selecionarGaragem(
                    transporte,
                    "ID da origem: "
                );

            if (origem == null)
            {
                destino = null;
                return false;
            }

            destino =
                selecionarGaragem(
                    transporte,
                    "ID do destino: "
                );

            if (destino == null)
            {
                return false;
            }

            if (origem.Id == destino.Id)
            {
                Console.WriteLine(
                    "Origem e destino não podem ser iguais."
                );

                return false;
            }

            return true;
        }
    }
}