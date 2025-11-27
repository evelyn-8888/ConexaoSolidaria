using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ConexaoSolidaria;
using MySql.Data.MySqlClient;

namespace Conexao_Solidaria
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void linkCadastro_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Cadastro cadastro = new Cadastro();

            // Quando a tela de cadastro fechar → fecha também o Login
            cadastro.FormClosed += (s, args) => this.Show();

            cadastro.Show();
            this.Hide();
        }
        

        private void bntEntrarLogin_Click_2(object sender, EventArgs e)
        {
            string email = txtEmailLogin.Text;
            string senhaDigitada = txtSenhaLogin.Text;

            string senhaHash = GerarHash(senhaDigitada);

            try
            {
                string strConexao = "Server=localhost;Database=conexao_solidaria;Uid=root;Pwd=IFSP2025;";
                using (var conexao = new MySqlConnection(strConexao))
                {
                    conexao.Open();

                    string sql = "SELECT nome, perfil_id, senha_hash FROM usuario WHERE email = @email";

                    using (var cmd = new MySqlCommand(sql, conexao))
                    {
                        cmd.Parameters.AddWithValue("@email", email);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string senhaBanco = reader["senha_hash"].ToString();

                                if (senhaBanco == senhaHash)
                                {
                                    MessageBox.Show("Login realizado com sucesso!");

                                    FormsTelaPrincipal painel = new FormsTelaPrincipal();

                                    // Quando o painel fechar → fecha o Login também
                                    painel.FormClosed += (s, args) => this.Close();

                                    painel.Show();
                                    this.Hide();
                                }
                                else
                                {
                                    MessageBox.Show("Senha incorreta!");
                                }
                            }
                            else
                            {
                                MessageBox.Show("Usuário não encontrado!");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private string GerarHash(string senha)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(senha));
                return BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }

        private void Login_Load(object sender, EventArgs e) { }

        private void linkEsqueceu_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RecuperarSenha recuperar = new RecuperarSenha();

            // Quando fechar a tela de recuperar → volta para o Login
            recuperar.FormClosed += (s, args) => this.Show();

            recuperar.Show();
            this.Hide();
        }
    }
}
