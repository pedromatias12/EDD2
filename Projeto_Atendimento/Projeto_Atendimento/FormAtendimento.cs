using System;
using System.Drawing;
using System.Windows.Forms;

namespace Trabalho_Atendimento
{
    internal class FormAtendimento : Form
    {
        private Senhas senhas;
        private Guiches guiches;

        private Button btnGerar;
        private Button btnAdicionar;
        private Button btnChamar;

        private NumericUpDown numQuantidadeGuiches;
        private NumericUpDown numGuiche;

        private ListBox lstSenhas;
        private ListBox lstAtendimentos;

        private Label lblTitulo;
        private Label lblQuantidade;
        private Label lblGuiche;
        private Label lblSenhas;
        private Label lblAtendimentos;

        public FormAtendimento()
        {
            this.senhas =
                new Senhas();

            this.guiches =
                new Guiches();

            this.Text =
                "Central de Atendimento";

            this.Size =
                new Size(900, 600);

            this.StartPosition =
                FormStartPosition.CenterScreen;

            this.FormBorderStyle =
                FormBorderStyle.FixedSingle;

            this.MaximizeBox = false;

            criarInterface();
        }

        private void criarInterface()
        {
            lblTitulo =
                new Label();

            lblTitulo.Text =
                "CENTRAL DE ATENDIMENTO";

            lblTitulo.Font =
                new Font(
                    "Arial",
                    18,
                    FontStyle.Bold
                );

            lblTitulo.AutoSize = true;

            lblTitulo.Location =
                new Point(
                    285,
                    20
                );

            this.Controls.Add(
                lblTitulo
            );

            btnGerar =
                new Button();

            btnGerar.Text =
                "Gerar Senha";

            btnGerar.Size =
                new Size(
                    150,
                    45
                );

            btnGerar.Location =
                new Point(
                    30,
                    80
                );

            btnGerar.Click +=
                btnGerar_Click;

            this.Controls.Add(
                btnGerar
            );


            lblQuantidade =
                new Label();

            lblQuantidade.Text =
                "Quantidade de guichês:";

            lblQuantidade.AutoSize =
                true;

            lblQuantidade.Location =
                new Point(
                    220,
                    75
                );

            this.Controls.Add(
                lblQuantidade
            );


            numQuantidadeGuiches =
                new NumericUpDown();

            numQuantidadeGuiches.Minimum =
                1;

            numQuantidadeGuiches.Maximum =
                20;

            numQuantidadeGuiches.Value =
                1;

            numQuantidadeGuiches.Location =
                new Point(
                    220,
                    100
                );

            numQuantidadeGuiches.Size =
                new Size(
                    100,
                    30
                );

            this.Controls.Add(
                numQuantidadeGuiches
            );


            btnAdicionar =
                new Button();

            btnAdicionar.Text =
                "Adicionar";

            btnAdicionar.Size =
                new Size(
                    120,
                    35
                );

            btnAdicionar.Location =
                new Point(
                    335,
                    95
                );

            btnAdicionar.Click +=
                btnAdicionar_Click;

            this.Controls.Add(
                btnAdicionar
            );


            lblGuiche =
                new Label();

            lblGuiche.Text =
                "Guichê:";

            lblGuiche.AutoSize =
                true;

            lblGuiche.Location =
                new Point(
                    510,
                    75
                );

            this.Controls.Add(
                lblGuiche
            );


            numGuiche =
                new NumericUpDown();

            numGuiche.Minimum =
                1;

            numGuiche.Maximum =
                100;

            numGuiche.Value =
                1;

            numGuiche.Location =
                new Point(
                    510,
                    100
                );

            numGuiche.Size =
                new Size(
                    100,
                    30
                );

            this.Controls.Add(
                numGuiche
            );


            btnChamar =
                new Button();

            btnChamar.Text =
                "Chamar";

            btnChamar.Size =
                new Size(
                    120,
                    35
                );

            btnChamar.Location =
                new Point(
                    625,
                    95
                );

            btnChamar.Click +=
                btnChamar_Click;

            this.Controls.Add(
                btnChamar
            );


            lblSenhas =
                new Label();

            lblSenhas.Text =
                "Senhas aguardando atendimento";

            lblSenhas.Font =
                new Font(
                    "Arial",
                    10,
                    FontStyle.Bold
                );

            lblSenhas.AutoSize =
                true;

            lblSenhas.Location =
                new Point(
                    30,
                    160
                );

            this.Controls.Add(
                lblSenhas
            );


            lstSenhas =
                new ListBox();

            lstSenhas.Location =
                new Point(
                    30,
                    190
                );

            lstSenhas.Size =
                new Size(
                    380,
                    320
                );

            this.Controls.Add(
                lstSenhas
            );


            lblAtendimentos =
                new Label();

            lblAtendimentos.Text =
                "Atendimentos realizados";

            lblAtendimentos.Font =
                new Font(
                    "Arial",
                    10,
                    FontStyle.Bold
                );

            lblAtendimentos.AutoSize =
                true;

            lblAtendimentos.Location =
                new Point(
                    450,
                    160
                );

            this.Controls.Add(
                lblAtendimentos
            );


            lstAtendimentos =
                new ListBox();

            lstAtendimentos.Location =
                new Point(
                    450,
                    190
                );

            lstAtendimentos.Size =
                new Size(
                    400,
                    320
                );

            this.Controls.Add(
                lstAtendimentos
            );
        }

        private void btnGerar_Click(
            object? sender,
            EventArgs e)
        {
            this.senhas.gerar();

            atualizarTela();
        }

        private void btnAdicionar_Click(
            object? sender,
            EventArgs e)
        {
            int quantidade =
                Convert.ToInt32(
                    numQuantidadeGuiches.Value
                );

            int proximoId =
                this.guiches.ListaGuiches.Count + 1;

            for (int i = 0;
                 i < quantidade;
                 i++)
            {
                Guiche guiche =
                    new Guiche(
                        proximoId
                    );

                this.guiches.adicionar(
                    guiche
                );

                proximoId++;
            }

            MessageBox.Show(
                quantidade +
                " guichê(s) adicionado(s) com sucesso."
            );

            atualizarTela();
        }

        private void btnChamar_Click(
            object? sender,
            EventArgs e)
        {
            int idGuiche =
                Convert.ToInt32(
                    numGuiche.Value
                );

            Guiche? guiche =
                this.guiches.buscar(
                    idGuiche
                );

            if (guiche == null)
            {
                MessageBox.Show(
                    "Guichê não encontrado."
                );

                return;
            }

            bool resultado =
                guiche.chamar(
                    this.senhas.FilaSenhas
                );

            if (resultado)
            {
                MessageBox.Show(
                    "Senha chamada pelo guichê " +
                    guiche.Id +
                    "."
                );
            }
            else
            {
                MessageBox.Show(
                    "Não existem senhas aguardando atendimento."
                );
            }

            atualizarTela();
        }

        private void atualizarTela()
        {
            lstSenhas.Items.Clear();

            foreach (Senha senha
                     in this.senhas.FilaSenhas)
            {
                lstSenhas.Items.Add(
                    senha.dadosParciais()
                );
            }


            lstAtendimentos.Items.Clear();

            foreach (Guiche guiche
                     in this.guiches.ListaGuiches)
            {
                lstAtendimentos.Items.Add(
                    "GUICHÊ " +
                    guiche.Id
                );

                if (guiche.Atendimentos.Count == 0)
                {
                    lstAtendimentos.Items.Add(
                        "Nenhum atendimento"
                    );
                }
                else
                {
                    foreach (Senha senha
                             in guiche.Atendimentos)
                    {
                        lstAtendimentos.Items.Add(
                            senha.dadosCompletos()
                        );
                    }
                }

                lstAtendimentos.Items.Add(
                    "------------------------------"
                );
            }
        }
    }
}