using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Data.SqlClient;

namespace Conexao_Solidaria
{
    public partial class Cadastro : Form
    {
        public Cadastro()
        {
            InitializeComponent();
        }

   
           

        private void Cadastro_Load(object sender, EventArgs e)
        {

        }


        private void linkCadastro_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormLogin login = new FormLogin();

            // Quando o Login for fechado, fecha também o Cadastro
            login.FormClosed += (s, args) => this.Close();

            login.Show();
            this.Hide();
        }

        private void bntCriarConta_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Tratamento de erro da biblioteca (exemplo exigido)
                int perfilId = int.Parse(comboEscolha.SelectedIndex.ToString()) + 1;

                // Validação regra de negócio
                if (txtSenha.Text != txtConfirmarSenha.Text)
                    throw new Exception("As senhas não coincidem!");

                var usuario = new ClasseUsuario(
                    txtNomeCompleto.Text,
                    txtEmail.Text,
                    txtSenha.Text,  // será gerado hash abaixo
                    perfilId
                );

                // Valida senha usando o método da classe
                usuario.ValidarSenha(txtSenha.Text);

                string senhaHash = GerarHash(txtSenha.Text);  // hash correto
                usuario.SenhaHash = senhaHash;

                var strConexao = "Server=localhost;Database=conexao_solidaria;Uid=root;Pwd=IFSP2025;";
                using (var conexao = new MySqlConnection(strConexao))
                {
                    conexao.Open();

                    string sql = @"
                INSERT INTO usuario (nome, email, senha_hash, perfil_id)
                VALUES (@nome, @email, @senha, @perfil)
            "
                    ;

                    using (var cmd = new MySqlCommand(sql, conexao))
                    {
                        cmd.Parameters.AddWithValue("@nome", usuario.Nome);
                        cmd.Parameters.AddWithValue("@email", usuario.Email);
                        cmd.Parameters.AddWithValue("@senha", usuario.SenhaHash);
                        cmd.Parameters.AddWithValue("@perfil", usuario.Perfil);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Conta criada com sucesso!");

                // Enviar o usuário para outra janela (requisito de referência)
                FormLogin login = new FormLogin();
                login.Show();
                this.Hide();
            }
            catch (FormatException)
            {
                MessageBox.Show("Escolha um perfil válido!", "Erro");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private string GerarHash(string senha)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(senha));
                return BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }


        private void Cadastro_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }



    }
}
