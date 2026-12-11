using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Trabalho_Teatro
{
    internal class FormTeatro : Form
    {
        private int[,] poltronas;

        private Panel pnlPoltronas;
        private Button btnFaturamento;
        private Label lblFaturamento;

        public FormTeatro()
        {
            this.poltronas =
                new int[15, 40];

            this.pnlPoltronas =
                new Panel();

            this.btnFaturamento =
                new Button();

            this.lblFaturamento =
                new Label();

            this.Text =
                "Teatro - Bilheteria";

            this.Size =
                new Size(
                    1250,
                    720
                );

            this.StartPosition =
                FormStartPosition.CenterScreen;

            criarInterface();
        }

        private void criarInterface()
        {
            Label lblTitulo =
                new Label();

            lblTitulo.Text =
                "BILHETERIA - MAPA DE POLTRONAS";

            lblTitulo.Font =
                new Font(
                    "Arial",
                    18,
                    FontStyle.Bold
                );

            lblTitulo.AutoSize =
                true;

            lblTitulo.Location =
                new Point(
                    380,
                    15
                );

            this.Controls.Add(
                lblTitulo
            );


            Label lblLegenda =
                new Label();

            lblLegenda.Text =
                "Vaga = Verde | Inteira = Vermelho | Meia = Laranja";

            lblLegenda.AutoSize =
                true;

            lblLegenda.Location =
                new Point(
                    410,
                    55
                );

            this.Controls.Add(
                lblLegenda
            );


            this.pnlPoltronas.Location =
                new Point(
                    20,
                    90
                );

            this.pnlPoltronas.Size =
                new Size(
                    1190,
                    480
                );

            this.pnlPoltronas.AutoScroll =
                true;

            this.pnlPoltronas.BorderStyle =
                BorderStyle.FixedSingle;

            this.Controls.Add(
                this.pnlPoltronas
            );


            criarPoltronas();


            this.btnFaturamento.Text =
                "Faturamento";

            this.btnFaturamento.Size =
                new Size(
                    150,
                    45
                );

            this.btnFaturamento.Location =
                new Point(
                    20,
                    590
                );

            this.btnFaturamento.Click +=
                btnFaturamento_Click;

            this.Controls.Add(
                this.btnFaturamento
            );


            this.lblFaturamento.Text =
                "Qtde de lugares ocupados: 0\n" +
                "Inteiras: 0 | Meias: 0\n" +
                "Valor da bilheteria: R$ 0,00";

            this.lblFaturamento.AutoSize =
                true;

            this.lblFaturamento.Font =
                new Font(
                    "Arial",
                    11,
                    FontStyle.Bold
                );

            this.lblFaturamento.Location =
                new Point(
                    200,
                    585
                );

            this.Controls.Add(
                this.lblFaturamento
            );
        }

        private void criarPoltronas()
        {
            int larguraBotao = 25;
            int alturaBotao = 25;

            int espacoX = 27;
            int espacoY = 29;

            int inicioX = 70;
            int inicioY = 25;

            for (int fileira = 0;
                 fileira < 15;
                 fileira++)
            {
                Label lblFileira =
                    new Label();

                lblFileira.Text =
                    "F" +
                    (fileira + 1)
                    .ToString("00");

                lblFileira.AutoSize =
                    true;

                lblFileira.Location =
                    new Point(
                        10,
                        inicioY +
                        fileira *
                        espacoY +
                        5
                    );

                this.pnlPoltronas.Controls.Add(
                    lblFileira
                );


                for (int coluna = 0;
                     coluna < 40;
                     coluna++)
                {
                    Button btnPoltrona =
                        new Button();

                    btnPoltrona.Text =
                        (coluna + 1)
                        .ToString();

                    btnPoltrona.Font =
                        new Font(
                            "Arial",
                            6
                        );

                    btnPoltrona.Size =
                        new Size(
                            larguraBotao,
                            alturaBotao
                        );

                    btnPoltrona.Location =
                        new Point(
                            inicioX +
                            coluna *
                            espacoX,

                            inicioY +
                            fileira *
                            espacoY
                        );

                    btnPoltrona.BackColor =
                        Color.LightGreen;

                    btnPoltrona.Tag =
                        new int[]
                        {
                            fileira,
                            coluna
                        };

                    btnPoltrona.Click +=
                        poltrona_Click;

                    this.pnlPoltronas.Controls.Add(
                        btnPoltrona
                    );
                }
            }
        }

        private void poltrona_Click(
            object? sender,
            EventArgs e)
        {
            if (sender is not Button botao)
            {
                return;
            }

            if (botao.Tag is not int[] posicao)
            {
                return;
            }

            int fileira =
                posicao[0];

            int coluna =
                posicao[1];

            if (!coordenadaValida(
                fileira,
                coluna))
            {
                MessageBox.Show(
                    "Poltrona inválida."
                );

                return;
            }


            if (this.poltronas[
                fileira,
                coluna] == 1)
            {
                MessageBox.Show(
                    "Essa poltrona já está ocupada com entrada INTEIRA.",
                    "Poltrona ocupada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }


            if (this.poltronas[
                fileira,
                coluna] == 2)
            {
                MessageBox.Show(
                    "Essa poltrona já está ocupada com MEIA ENTRADA.",
                    "Poltrona ocupada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }


            double valor =
                valorFileira(
                    fileira
                );


            DialogResult resultado =
                MessageBox.Show(
                    "Fileira: " +
                    (fileira + 1) +
                    "\nPoltrona: " +
                    (coluna + 1) +
                    "\nValor inteiro: " +
                    valor.ToString(
                        "C2",
                        new CultureInfo(
                            "pt-BR"
                        )
                    ) +
                    "\n\n" +
                    "SIM = Entrada Inteira\n" +
                    "NÃO = Meia Entrada\n" +
                    "CANCELAR = Não reservar",

                    "Tipo de Reserva",

                    MessageBoxButtons
                    .YesNoCancel,

                    MessageBoxIcon
                    .Question
                );


            if (resultado ==
                DialogResult.Yes)
            {
                this.poltronas[
                    fileira,
                    coluna] = 1;

                botao.BackColor =
                    Color.LightCoral;

                botao.Text =
                    "I";
            }
            else if (
                resultado ==
                DialogResult.No)
            {
                this.poltronas[
                    fileira,
                    coluna] = 2;

                botao.BackColor =
                    Color.Orange;

                botao.Text =
                    "M";
            }
        }

        private double valorFileira(
            int fileira)
        {
            int numeroFileira =
                fileira + 1;

            if (numeroFileira >= 1 &&
                numeroFileira <= 5)
            {
                return 50.00;
            }

            if (numeroFileira >= 6 &&
                numeroFileira <= 10)
            {
                return 30.00;
            }

            return 15.00;
        }

        private bool coordenadaValida(
            int fileira,
            int coluna)
        {
            return
                fileira >= 0 &&
                fileira < 15 &&
                coluna >= 0 &&
                coluna < 40;
        }

        private void btnFaturamento_Click(
            object? sender,
            EventArgs e)
        {
            int quantidadeTotal = 0;
            int quantidadeInteiras = 0;
            int quantidadeMeias = 0;

            double faturamento = 0;


            for (int fileira = 0;
                 fileira < 15;
                 fileira++)
            {
                for (int coluna = 0;
                     coluna < 40;
                     coluna++)
                {
                    int estado =
                        this.poltronas[
                            fileira,
                            coluna
                        ];

                    if (estado == 1)
                    {
                        quantidadeTotal++;
                        quantidadeInteiras++;

                        faturamento +=
                            valorFileira(
                                fileira
                            );
                    }
                    else if (estado == 2)
                    {
                        quantidadeTotal++;
                        quantidadeMeias++;

                        faturamento +=
                            valorFileira(
                                fileira
                            ) / 2;
                    }
                }
            }


            this.lblFaturamento.Text =
                "Qtde de lugares ocupados: " +
                quantidadeTotal +
                "\n" +
                "Inteiras: " +
                quantidadeInteiras +
                " | Meias: " +
                quantidadeMeias +
                "\n" +
                "Valor da bilheteria: " +
                faturamento.ToString(
                    "C2",
                    new CultureInfo(
                        "pt-BR"
                    )
                );
        }
    }
}