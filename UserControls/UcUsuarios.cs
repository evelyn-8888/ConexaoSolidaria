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
    public partial class UcUsuarios : UserControl
    {
        string strConexao = "Server=localhost;Database=conexao_solidaria;Uid=root;Pwd=IFSP2025;";
        public UcUsuarios()
        {
            InitializeComponent();
            
        }

        
        private void dataGridUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnNovoUsuario_Click(object sender, EventArgs e)
        {

        }

        private void btnEditar_Click(object sender, EventArgs e)
        {

        }

        private void UcUsuarios_Load(object sender, EventArgs e)
        {

        }
    }
}
