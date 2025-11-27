using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace ConexaoSolidaria.UserControls
{
    public partial class UcDoacoes : UserControl
    {
        string strConexao = "Server=localhost;Database=conexao_solidaria;Uid=root;Pwd=IFSP2025;";

        public UcDoacoes()
        {
            InitializeComponent();

            this.Load += UcDoacoes_Load;
            btnPesquisar.Click += BtnPesquisar_Click;
            btnAdicionar.Click += BtnAdicionar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnExcluir.Click += btnExcluir_Click;
        }

       
        // CARREGAR PRODUTOS
        
        private void UcDoacoes_Load(object sender, EventArgs e)
        {
            CarregarProdutos();
        }

        private void CarregarProdutos(string filtro = "")
        {
            var conexao = new MySqlConnection(strConexao);
            conexao.Open();

            string sql = @"
                SELECT 
                    p.id AS ID,
                    p.nome AS Produto,
                    p.descricao AS Descricao,
                    p.validade AS Validade,
                    p.quantidade AS Quantidade,
                    c.nome AS Categoria
                FROM produto p
                INNER JOIN categoria c ON c.id = p.categoria_id
            ";

            if (filtro != "")
                sql += " WHERE p.nome LIKE @filtro";

            var cmd = new MySqlCommand(sql, conexao);

            if (filtro != "")
                cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");

            var da = new MySqlDataAdapter(cmd);
            var dt = new DataTable();
            da.Fill(dt);

            dataGridViewProdutos.DataSource = dt;

            conexao.Close();
        }

        
        // PESQUISAR
     
        private void BtnPesquisar_Click(object sender, EventArgs e)
        {
            CarregarProdutos(txtBuscarProdutos.Text);
        }

        // ADICIONAR
    
        private void BtnAdicionar_Click(object sender, EventArgs e)
        {
            if (dataGridViewProdutos.SelectedRows.Count == 0) return;

            var row = dataGridViewProdutos.SelectedRows[0];

            var conexao = new MySqlConnection(strConexao);
            conexao.Open();

            string sql = @"
        INSERT INTO produto (nome, descricao, validade, quantidade, categoria_id)
        VALUES (@nome, @desc, @val, @qtd, 1)";

            var cmd = new MySqlCommand(sql, conexao);
            cmd.Parameters.AddWithValue("@nome", row.Cells["Produto"].Value);
            cmd.Parameters.AddWithValue("@desc", row.Cells["Descricao"].Value);
            cmd.Parameters.AddWithValue("@val", row.Cells["Validade"].Value);
            cmd.Parameters.AddWithValue("@qtd", row.Cells["Quantidade"].Value);

            cmd.ExecuteNonQuery();
            conexao.Close();

            CarregarProdutos(); // Recarrega com o ID gerado
        }


        // EDITAR (salva TODAS as linhas)
      
        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (dataGridViewProdutos.SelectedRows.Count == 0) return;

            var row = dataGridViewProdutos.SelectedRows[0];

            if (row.Cells["ID"].Value == null || row.Cells["ID"].Value.ToString() == "")
                return; // Não edita linhas sem ID

            var conexao = new MySqlConnection(strConexao);
            conexao.Open();

            string sql =
                "UPDATE produto SET nome=@nome, descricao=@desc, validade=@val, quantidade=@qtd WHERE id=@id";

            var cmd = new MySqlCommand(sql, conexao);

            cmd.Parameters.AddWithValue("@id", row.Cells["ID"].Value);
            cmd.Parameters.AddWithValue("@nome", row.Cells["Produto"].Value);
            cmd.Parameters.AddWithValue("@desc", row.Cells["Descricao"].Value);
            cmd.Parameters.AddWithValue("@val", row.Cells["Validade"].Value);
            cmd.Parameters.AddWithValue("@qtd", row.Cells["Quantidade"].Value);

            cmd.ExecuteNonQuery();
            conexao.Close();

            CarregarProdutos();
        }

        
        // EXCLUIR
      
        private void btnExcluir_Click(object sender, EventArgs e)
        {
                if (dataGridViewProdutos.SelectedRows.Count == 0)
                return;

            var idCell = dataGridViewProdutos.SelectedRows[0].Cells["ID"].Value;

            if (idCell == null || idCell == DBNull.Value) return;

            int id = Convert.ToInt32(idCell);

            var conexao = new MySqlConnection(strConexao);
            conexao.Open();

            // 1️⃣ APAGAR MOVIMENTAÇÕES PRIMEIRO
            string sqlMov = "DELETE FROM movimentacao_estoque WHERE produto_id=@id";
            var cmdMov = new MySqlCommand(sqlMov, conexao);
            cmdMov.Parameters.AddWithValue("@id", id);
            cmdMov.ExecuteNonQuery();

            // 2️⃣ AGORA APAGAR O PRODUTO
            string sqlProd = "DELETE FROM produto WHERE id=@id";
            var cmdProd = new MySqlCommand(sqlProd, conexao);
            cmdProd.Parameters.AddWithValue("@id", id);
            cmdProd.ExecuteNonQuery();

            conexao.Close();
            CarregarProdutos();
        }

        private void btnAdicionar_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewProdutos.SelectedRows.Count == 0)
                    throw new Exception("Selecione um produto para editar!");

                var row = dataGridViewProdutos.SelectedRows[0];

                if (row.Cells["ID"].Value == null)
                    throw new Exception("Produto inválido! Sem ID.");

                // validações
                if (string.IsNullOrWhiteSpace(row.Cells["Produto"].Value?.ToString()))
                    throw new Exception("O nome não pode estar vazio!");

                if (!int.TryParse(row.Cells["Quantidade"].Value?.ToString(), out int qtd))
                    throw new Exception("Quantidade inválida!");

                using (var conexao = new MySqlConnection(strConexao))
                {
                    conexao.Open();

                    string sql = @"
                UPDATE produto 
                SET nome=@nome, descricao=@desc, validade=@val, quantidade=@qtd 
                WHERE id=@id";

                    var cmd = new MySqlCommand(sql, conexao);

                    cmd.Parameters.AddWithValue("@id", row.Cells["ID"].Value);
                    cmd.Parameters.AddWithValue("@nome", row.Cells["Produto"].Value);
                    cmd.Parameters.AddWithValue("@desc", row.Cells["Descricao"].Value);
                    cmd.Parameters.AddWithValue("@val", row.Cells["Validade"].Value);
                    cmd.Parameters.AddWithValue("@qtd", qtd);

                    cmd.ExecuteNonQuery();
                }

                CarregarProdutos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao editar: " + ex.Message);
            }
        }


    }
    }

