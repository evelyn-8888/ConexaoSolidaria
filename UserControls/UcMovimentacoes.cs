using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ConexaoSolidaria.UserControls
{
    public partial class UcMovimentacoes : UserControl
    {
        string strConexao = "Server=localhost;Database=conexao_solidaria;Uid=root;Pwd=IFSP2025;";

        public UcMovimentacoes()
        {
            InitializeComponent();
        }

        private void UcMovimentacoes_Load(object sender, EventArgs e)
        {
            CarregarMovimentacoes();
            AtualizarCards();
        }

        // ==========================================
        //   CARREGAR TODAS AS MOVIMENTAÇÕES
        // ==========================================
        private void CarregarMovimentacoes()
        {
            using (var conexao = new MySqlConnection(strConexao))
            {
                conexao.Open();
                
                string sql =
                    "SELECT m.id, DATE_FORMAT(m.data_movimentacao, '%d/%m/%Y %H:%i') AS data_movimentacao, " +
                    "p.nome AS produto, m.tipo_movimentacao, m.quantidade, m.descricao " +
                    "FROM movimentacao_estoque m " +
                    "INNER JOIN produto p ON m.produto_id = p.id " +
                    "ORDER BY m.data_movimentacao DESC";

                using (var da = new MySqlDataAdapter(sql, conexao))
                {
                    var dt = new DataTable();
                    da.Fill(dt); 
                    dataGridViewMovimentacoes.DataSource = dt;
                }
            }
        }

        // ==========================================
        //     CARDS — Entradas / Saídas / Saldo
        // ==========================================
        private void AtualizarCards()
        {
            try
            {
                using (var conexao = new MySqlConnection(strConexao))
                {
                    conexao.Open();

                    string sqlEntradas =
                        "SELECT COALESCE(SUM(quantidade),0) FROM movimentacao_estoque WHERE tipo_movimentacao='entrada'";

                    string sqlSaidas =
                        "SELECT COALESCE(SUM(quantidade),0) FROM movimentacao_estoque WHERE tipo_movimentacao='saida'";

                    int entradas = Convert.ToInt32(new MySqlCommand(sqlEntradas, conexao).ExecuteScalar());
                    int saidas = Convert.ToInt32(new MySqlCommand(sqlSaidas, conexao).ExecuteScalar());

                    lblEntradas.Text = entradas + " unidades";
                    lblSaidas.Text = saidas + " unidades";

                    int saldo = entradas - saidas;
                    lblSaldo.Text = saldo + " unidades";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar cards: " + ex.Message);
            }
        }

        // ==========================================
        //           PESQUISAR (BOTÃO)
        // ==========================================
        private void Pesquisar(string texto)
        {
            using (var conexao = new MySqlConnection(strConexao))
            {
                conexao.Open();

                string sql =
                    "SELECT m.id, DATE_FORMAT(m.data_movimentacao, '%d/%m/%Y %H:%i') AS data_movimentacao, " +
                    "p.nome AS produto, m.tipo_movimentacao, m.quantidade, m.descricao " +
                    "FROM movimentacao_estoque m " +
                    "INNER JOIN produto p ON m.produto_id = p.id " +
                    "WHERE p.nome LIKE @pesq OR m.descricao LIKE @pesq " +
                    "ORDER BY m.data_movimentacao DESC";

                using (var cmd = new MySqlCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@pesq", "%" + texto + "%");

                    using (var da = new MySqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        dataGridViewMovimentacoes.DataSource = dt;
                    }
                }
            }
        }

        // ==========================================
        //        EVENTO DO BOTÃO PESQUISAR
        // ==========================================
        
        private void btnPesquisar_Click_1(object sender, EventArgs e)
        {
            var termo = txtPesquisar.Text?.Trim() ?? "";
            if (string.IsNullOrEmpty(termo))
            {
                CarregarMovimentacoes(); // mostra tudo se a busca estiver vazia
                return;
            }
            Pesquisar(termo);
        }
    }
}
