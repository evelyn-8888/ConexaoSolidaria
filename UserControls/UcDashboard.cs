using System;
using System.Collections.Generic;
using System.ComponentModel;
using ConexaoSolidaria;
using MySql.Data.MySqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConexaoSolidaria.UserControls
{
    public partial class UcDashboard : UserControl
    {
        string strConexao = "Server=localhost;Database=conexao_solidaria;Uid=root;Pwd=Bola2005.;";

        public UcDashboard()
        {
            InitializeComponent();
            this.Load += UcDashboard_Load;
        }

        private void UcDashboard_Load(object sender, EventArgs e)
        {
            CarregarTotais();
            CarregarAtividades();
            CarregarProdutosMaisDoados();
        }


        //       TOTAIS

        private void CarregarTotais()
        {
            using (var conexao = new MySqlConnection(strConexao))
            {
                conexao.Open();

                lblProdutosNumero.Text =
                    new MySqlCommand("SELECT COUNT(*) FROM produto", conexao)
                    .ExecuteScalar().ToString();

                lblDoacoesNumero.Text =
                    new MySqlCommand("SELECT COUNT(*) FROM doacao", conexao)
                    .ExecuteScalar().ToString();

                lblDoadoresNumero.Text =
                    new MySqlCommand("SELECT COUNT(*) FROM doador", conexao)
                    .ExecuteScalar().ToString();
            }
        }

        //   LISTA DE ATIVIDADES

        private void CarregarAtividades()
        {
            listViewAtividades.Items.Clear();

            using (var conexao = new MySqlConnection(strConexao))
            {
                conexao.Open();

                string sql = @"
                    SELECT 
                        descricao,
                        data_movimentacao
                    FROM movimentacao_estoque
                    ORDER BY data_movimentacao DESC
                    LIMIT 5;
                ";

                using (var cmd = new MySqlCommand(sql, conexao))
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        string atividade = rd["descricao"].ToString();
                        string data = Convert.ToDateTime(rd["data_movimentacao"])
                                        .ToString("dd/MM/yyyy HH:mm");

                        var item = new ListViewItem(atividade);
                        item.SubItems.Add(data);

                        listViewAtividades.Items.Add(item);
                    }
                }
            }
        }

        //   LISTA PRODUTOS MAIS DOADOS
        private void CarregarProdutosMaisDoados()
        {
            listViewMaisDoados.Items.Clear();

            using (var conexao = new MySqlConnection(strConexao))
            {
                conexao.Open();

                string sql = @"
                    SELECT 
                        p.nome,
                        SUM(d.quantidade) AS total_doado
                    FROM doacao d
                    INNER JOIN produto p ON p.id = d.produto_id
                    GROUP BY p.nome
                    ORDER BY total_doado DESC
                    LIMIT 5;
                ";

                using (var cmd = new MySqlCommand(sql, conexao))
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        var item = new ListViewItem(rd["nome"].ToString());
                        item.SubItems.Add(rd["total_doado"].ToString());

                        listViewMaisDoados.Items.Add(item);
                    }
                }
            }
        }


        //      BOTÃO SAIR

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
