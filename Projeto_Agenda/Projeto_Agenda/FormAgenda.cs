using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Trabalho_Agenda_Forms
{
    internal class FormAgenda : Form
    {
        private Contatos contatos;
        private List<Telefone> telefonesTemporarios;

        private Label lblTitulo;
        private Label lblNome;
        private Label lblEmail;
        private Label lblNascimento;

        private TextBox txtNome;
        private TextBox txtEmail;

        private NumericUpDown numDia;
        private NumericUpDown numMes;
        private NumericUpDown numAno;

        private Label lblTipoTelefone;
        private Label lblNumeroTelefone;

        private TextBox txtTipoTelefone;
        private TextBox txtNumeroTelefone;

        private CheckBox chkPrincipal;

        private Button btnAdicionarTelefone;

        private ListBox lstTelefones;

        private Button btnAdicionar;
        private Button btnPesquisar;
        private Button btnAlterar;
        private Button btnRemover;
        private Button btnListar;
        private Button btnLimpar;

        private ListBox lstContatos;

        public FormAgenda()
        {
            this.contatos =
                new Contatos();

            this.telefonesTemporarios =
                new List<Telefone>();

            this.Text =
                "Agenda de Contatos";

            this.Size =
                new Size(
                    1000,
                    680
                );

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
                "AGENDA DE CONTATOS";

            lblTitulo.Font =
                new Font(
                    "Arial",
                    18,
                    FontStyle.Bold
                );

            lblTitulo.AutoSize = true;

            lblTitulo.Location =
                new Point(
                    350,
                    20
                );

            this.Controls.Add(
                lblTitulo
            );


            lblNome =
                new Label();

            lblNome.Text =
                "Nome:";

            lblNome.AutoSize =
                true;

            lblNome.Location =
                new Point(
                    30,
                    80
                );

            this.Controls.Add(
                lblNome
            );


            txtNome =
                new TextBox();

            txtNome.Location =
                new Point(
                    30,
                    105
                );

            txtNome.Size =
                new Size(
                    280,
                    30
                );

            this.Controls.Add(
                txtNome
            );


            lblEmail =
                new Label();

            lblEmail.Text =
                "E-mail:";

            lblEmail.AutoSize =
                true;

            lblEmail.Location =
                new Point(
                    340,
                    80
                );

            this.Controls.Add(
                lblEmail
            );


            txtEmail =
                new TextBox();

            txtEmail.Location =
                new Point(
                    340,
                    105
                );

            txtEmail.Size =
                new Size(
                    280,
                    30
                );

            this.Controls.Add(
                txtEmail
            );


            lblNascimento =
                new Label();

            lblNascimento.Text =
                "Data de nascimento:";

            lblNascimento.AutoSize =
                true;

            lblNascimento.Location =
                new Point(
                    650,
                    80
                );

            this.Controls.Add(
                lblNascimento
            );


            numDia =
                new NumericUpDown();

            numDia.Minimum = 1;
            numDia.Maximum = 31;
            numDia.Value = 1;

            numDia.Location =
                new Point(
                    650,
                    105
                );

            numDia.Size =
                new Size(
                    60,
                    30
                );

            this.Controls.Add(
                numDia
            );


            numMes =
                new NumericUpDown();

            numMes.Minimum = 1;
            numMes.Maximum = 12;
            numMes.Value = 1;

            numMes.Location =
                new Point(
                    720,
                    105
                );

            numMes.Size =
                new Size(
                    60,
                    30
                );

            this.Controls.Add(
                numMes
            );


            numAno =
                new NumericUpDown();

            numAno.Minimum = 1900;
            numAno.Maximum = 2100;
            numAno.Value = 2000;

            numAno.Location =
                new Point(
                    790,
                    105
                );

            numAno.Size =
                new Size(
                    80,
                    30
                );

            this.Controls.Add(
                numAno
            );


            lblTipoTelefone =
                new Label();

            lblTipoTelefone.Text =
                "Tipo do telefone:";

            lblTipoTelefone.AutoSize =
                true;

            lblTipoTelefone.Location =
                new Point(
                    30,
                    160
                );

            this.Controls.Add(
                lblTipoTelefone
            );


            txtTipoTelefone =
                new TextBox();

            txtTipoTelefone.Location =
                new Point(
                    30,
                    185
                );

            txtTipoTelefone.Size =
                new Size(
                    150,
                    30
                );

            this.Controls.Add(
                txtTipoTelefone
            );


            lblNumeroTelefone =
                new Label();

            lblNumeroTelefone.Text =
                "Número:";

            lblNumeroTelefone.AutoSize =
                true;

            lblNumeroTelefone.Location =
                new Point(
                    200,
                    160
                );

            this.Controls.Add(
                lblNumeroTelefone
            );


            txtNumeroTelefone =
                new TextBox();

            txtNumeroTelefone.Location =
                new Point(
                    200,
                    185
                );

            txtNumeroTelefone.Size =
                new Size(
                    180,
                    30
                );

            this.Controls.Add(
                txtNumeroTelefone
            );


            chkPrincipal =
                new CheckBox();

            chkPrincipal.Text =
                "Principal";

            chkPrincipal.AutoSize =
                true;

            chkPrincipal.Location =
                new Point(
                    400,
                    187
                );

            this.Controls.Add(
                chkPrincipal
            );


            btnAdicionarTelefone =
                new Button();

            btnAdicionarTelefone.Text =
                "Adicionar telefone";

            btnAdicionarTelefone.Location =
                new Point(
                    500,
                    180
                );

            btnAdicionarTelefone.Size =
                new Size(
                    150,
                    35
                );

            btnAdicionarTelefone.Click +=
                btnAdicionarTelefone_Click;

            this.Controls.Add(
                btnAdicionarTelefone
            );


            lstTelefones =
                new ListBox();

            lstTelefones.Location =
                new Point(
                    680,
                    160
                );

            lstTelefones.Size =
                new Size(
                    280,
                    100
                );

            this.Controls.Add(
                lstTelefones
            );


            btnAdicionar =
                new Button();

            btnAdicionar.Text =
                "Adicionar Contato";

            btnAdicionar.Location =
                new Point(
                    30,
                    280
                );

            btnAdicionar.Size =
                new Size(
                    140,
                    40
                );

            btnAdicionar.Click +=
                btnAdicionar_Click;

            this.Controls.Add(
                btnAdicionar
            );


            btnPesquisar =
                new Button();

            btnPesquisar.Text =
                "Pesquisar";

            btnPesquisar.Location =
                new Point(
                    180,
                    280
                );

            btnPesquisar.Size =
                new Size(
                    120,
                    40
                );

            btnPesquisar.Click +=
                btnPesquisar_Click;

            this.Controls.Add(
                btnPesquisar
            );


            btnAlterar =
                new Button();

            btnAlterar.Text =
                "Alterar";

            btnAlterar.Location =
                new Point(
                    310,
                    280
                );

            btnAlterar.Size =
                new Size(
                    120,
                    40
                );

            btnAlterar.Click +=
                btnAlterar_Click;

            this.Controls.Add(
                btnAlterar
            );


            btnRemover =
                new Button();

            btnRemover.Text =
                "Remover";

            btnRemover.Location =
                new Point(
                    440,
                    280
                );

            btnRemover.Size =
                new Size(
                    120,
                    40
                );

            btnRemover.Click +=
                btnRemover_Click;

            this.Controls.Add(
                btnRemover
            );


            btnListar =
                new Button();

            btnListar.Text =
                "Listar Contatos";

            btnListar.Location =
                new Point(
                    570,
                    280
                );

            btnListar.Size =
                new Size(
                    140,
                    40
                );

            btnListar.Click +=
                btnListar_Click;

            this.Controls.Add(
                btnListar
            );


            btnLimpar =
                new Button();

            btnLimpar.Text =
                "Limpar";

            btnLimpar.Location =
                new Point(
                    720,
                    280
                );

            btnLimpar.Size =
                new Size(
                    120,
                    40
                );

            btnLimpar.Click +=
                btnLimpar_Click;

            this.Controls.Add(
                btnLimpar
            );


            lstContatos =
                new ListBox();

            lstContatos.Location =
                new Point(
                    30,
                    350
                );

            lstContatos.Size =
                new Size(
                    930,
                    240
                );

            this.Controls.Add(
                lstContatos
            );
        }

        private void btnAdicionarTelefone_Click(
            object? sender,
            EventArgs e)
        {
            if (txtNumeroTelefone.Text == "")
            {
                MessageBox.Show(
                    "Informe o número do telefone."
                );

                return;
            }

            Telefone telefone =
                new Telefone(
                    txtTipoTelefone.Text,
                    txtNumeroTelefone.Text,
                    chkPrincipal.Checked
                );

            this.telefonesTemporarios.Add(
                telefone
            );

            atualizarTelefones();

            txtTipoTelefone.Clear();
            txtNumeroTelefone.Clear();

            chkPrincipal.Checked =
                false;
        }

        private void btnAdicionar_Click(
            object? sender,
            EventArgs e)
        {
            if (txtEmail.Text == "" ||
                txtNome.Text == "")
            {
                MessageBox.Show(
                    "Informe o nome e o e-mail."
                );

                return;
            }

            Contato contato =
                criarContatoTela();

            if (this.contatos.adicionar(
                contato))
            {
                MessageBox.Show(
                    "Contato adicionado com sucesso."
                );

                limparTela();
                atualizarContatos();
            }
            else
            {
                MessageBox.Show(
                    "Já existe um contato com esse e-mail."
                );
            }
        }

        private void btnPesquisar_Click(
            object? sender,
            EventArgs e)
        {
            if (txtEmail.Text == "")
            {
                MessageBox.Show(
                    "Informe o e-mail do contato."
                );

                return;
            }

            Contato pesquisa =
                new Contato();

            pesquisa.Email =
                txtEmail.Text;

            Contato? contato =
                this.contatos.pesquisar(
                    pesquisa
                );

            if (contato == null)
            {
                MessageBox.Show(
                    "Contato não encontrado."
                );

                return;
            }

            preencherTela(
                contato
            );

            MessageBox.Show(
                "Contato encontrado."
            );
        }

        private void btnAlterar_Click(
            object? sender,
            EventArgs e)
        {
            if (txtEmail.Text == "")
            {
                MessageBox.Show(
                    "Informe o e-mail do contato."
                );

                return;
            }

            Contato contato =
                criarContatoTela();

            if (this.contatos.alterar(
                contato))
            {
                MessageBox.Show(
                    "Contato alterado com sucesso."
                );

                limparTela();
                atualizarContatos();
            }
            else
            {
                MessageBox.Show(
                    "Contato não encontrado."
                );
            }
        }

        private void btnRemover_Click(
            object? sender,
            EventArgs e)
        {
            if (txtEmail.Text == "")
            {
                MessageBox.Show(
                    "Informe o e-mail do contato."
                );

                return;
            }

            Contato contato =
                new Contato();

            contato.Email =
                txtEmail.Text;

            if (this.contatos.remover(
                contato))
            {
                MessageBox.Show(
                    "Contato removido com sucesso."
                );

                limparTela();
                atualizarContatos();
            }
            else
            {
                MessageBox.Show(
                    "Contato não encontrado."
                );
            }
        }

        private void btnListar_Click(
            object? sender,
            EventArgs e)
        {
            atualizarContatos();
        }

        private void btnLimpar_Click(
            object? sender,
            EventArgs e)
        {
            limparTela();
        }

        private Contato criarContatoTela()
        {
            Data data =
                new Data(
                    Convert.ToInt32(
                        numDia.Value
                    ),
                    Convert.ToInt32(
                        numMes.Value
                    ),
                    Convert.ToInt32(
                        numAno.Value
                    )
                );

            Contato contato =
                new Contato(
                    txtEmail.Text,
                    txtNome.Text,
                    data
                );

            foreach (Telefone telefone
                     in this.telefonesTemporarios)
            {
                contato.adicionarTelefone(
                    telefone
                );
            }

            return contato;
        }

        private void preencherTela(
            Contato contato)
        {
            txtNome.Text =
                contato.Nome;

            txtEmail.Text =
                contato.Email;

            numDia.Value =
                contato.DtNasc.Dia;

            numMes.Value =
                contato.DtNasc.Mes;

            numAno.Value =
                contato.DtNasc.Ano;

            this.telefonesTemporarios.Clear();

            foreach (Telefone telefone
                     in contato.Telefones)
            {
                this.telefonesTemporarios.Add(
                    new Telefone(
                        telefone.Tipo,
                        telefone.Numero,
                        telefone.Principal
                    )
                );
            }

            atualizarTelefones();
        }

        private void atualizarTelefones()
        {
            lstTelefones.Items.Clear();

            foreach (Telefone telefone
                     in this.telefonesTemporarios)
            {
                lstTelefones.Items.Add(
                    telefone.ToString()
                );
            }
        }

        private void atualizarContatos()
        {
            lstContatos.Items.Clear();

            foreach (Contato contato
                     in this.contatos.Agenda)
            {
                lstContatos.Items.Add(
                    contato.ToString()
                );
            }

            if (this.contatos.Agenda.Count == 0)
            {
                lstContatos.Items.Add(
                    "Nenhum contato cadastrado."
                );
            }
        }

        private void limparTela()
        {
            txtNome.Clear();
            txtEmail.Clear();

            numDia.Value = 1;
            numMes.Value = 1;
            numAno.Value = 2000;

            txtTipoTelefone.Clear();
            txtNumeroTelefone.Clear();

            chkPrincipal.Checked =
                false;

            this.telefonesTemporarios.Clear();

            lstTelefones.Items.Clear();
        }
    }
}