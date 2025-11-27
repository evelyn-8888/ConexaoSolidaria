using System;
using System.Windows.Forms;

namespace Conexao_Solidaria
{
    public partial class RecuperarSenha : Form
    {
        public RecuperarSenha()
        {
            InitializeComponent();
        }

        private void RecuperarSenha_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void linkVoltarLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormLogin login = new FormLogin();

            // Quando o login fechar, fecha também o RecuperarSenha
            login.FormClosed += (s, args) => this.Close();

            login.Show();
            this.Hide();
        }

        private void bntEnviarInstrucoes_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmailRecuperarSenha.Text))
            {
                MessageBox.Show("Por favor, insira seu e-mail cadastrado.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!txtEmailRecuperarSenha.Text.Contains("@") || !txtEmailRecuperarSenha.Text.Contains("."))
            {
                MessageBox.Show("Digite um e-mail válido.", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(
                $"Se o e-mail {txtEmailRecuperarSenha.Text} estiver cadastrado, enviaremos as instruções.",
                "E-mail enviado", MessageBoxButtons.OK, MessageBoxIcon.Information
            );

            FormLogin login = new FormLogin();
            login.FormClosed += (s, args) => this.Close();
            login.Show();
            this.Hide();
        }

        private void RecuperarSenha_Load(object sender, EventArgs e)
        {

        }
    }
}

