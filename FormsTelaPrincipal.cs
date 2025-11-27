using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Conexao_Solidaria;
using ConexaoSolidaria.UserControls;

namespace ConexaoSolidaria
{
    public partial class FormsTelaPrincipal : Form
    {
        public FormsTelaPrincipal()
        {
            InitializeComponent();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            pnlConteudo.Controls.Clear(); // limpa o painel antes de abrir outro formulário


            pnlConteudo.Controls.Clear(); // limpa o painel

            UcDashboard dash = new UcDashboard();
            dash.Dock = DockStyle.Fill;

            pnlConteudo.Controls.Add(dash);
        }

        private void btnUsuario_Click(object sender, EventArgs e)
        {
            pnlConteudo.Controls.Clear(); // limpa o painel antes de abrir outro formulário


            pnlConteudo.Controls.Clear(); // limpa o painel

            UcUsuarios dash = new UcUsuarios();
            dash.Dock = DockStyle.Fill;

            pnlConteudo.Controls.Add(dash);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide(); // esconde o form atual
            FormLogin login = new FormLogin();
            login.Show();
        }

        private void btnDoadores_Click(object sender, EventArgs e)
        {
            pnlConteudo.Controls.Clear(); // limpa o painel antes de abrir outro formulário


            pnlConteudo.Controls.Clear(); // limpa o painel

            UcDoadores dash = new UcDoadores();
            dash.Dock = DockStyle.Fill;

            pnlConteudo.Controls.Add(dash);
        }

        private void btnProdutos_Click(object sender, EventArgs e)
        {
            pnlConteudo.Controls.Clear(); // limpa o painel antes de abrir outro formulário


            pnlConteudo.Controls.Clear(); // limpa o painel

            UcProdutos dash = new UcProdutos();
            dash.Dock = DockStyle.Fill;

            pnlConteudo.Controls.Add(dash);
        }

        private void btnMovimentacoes_Click(object sender, EventArgs e)
        {
            pnlConteudo.Controls.Clear(); // limpa o painel antes de abrir outro formulário


            pnlConteudo.Controls.Clear(); // limpa o painel

            UcMovimentacoes dash = new UcMovimentacoes();
            dash.Dock = DockStyle.Fill;

            pnlConteudo.Controls.Add(dash);
        }

        private void btnDoacoes_Click(object sender, EventArgs e)
        {
            pnlConteudo.Controls.Clear(); // limpa o painel antes de abrir outro formulário


            pnlConteudo.Controls.Clear(); // limpa o painel

            UcDoacoes dash = new UcDoacoes();
            dash.Dock = DockStyle.Fill;

            pnlConteudo.Controls.Add(dash);
        }
    }
}
