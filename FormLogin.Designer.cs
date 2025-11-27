namespace Conexao_Solidaria
{
    partial class FormLogin
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblTitulo2 = new System.Windows.Forms.Label();
            this.lblSubTitulo = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.linkCadastro = new System.Windows.Forms.LinkLabel();
            this.bntEntrarLogin = new System.Windows.Forms.Button();
            this.linkEsqueceu = new System.Windows.Forms.LinkLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSenhaLogin = new System.Windows.Forms.TextBox();
            this.txtEmailLogin = new System.Windows.Forms.TextBox();
            this.lblSenha = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblRodape = new System.Windows.Forms.Label();
            this.pictureBox11 = new System.Windows.Forms.PictureBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox11)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(579, 95);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(108, 28);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "CONEXÃO";
            this.lblTitulo.UseWaitCursor = true;
            // 
            // lblTitulo2
            // 
            this.lblTitulo2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblTitulo2.AutoSize = true;
            this.lblTitulo2.BackColor = System.Drawing.SystemColors.Control;
            this.lblTitulo2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo2.ForeColor = System.Drawing.Color.Teal;
            this.lblTitulo2.Location = new System.Drawing.Point(580, 123);
            this.lblTitulo2.Name = "lblTitulo2";
            this.lblTitulo2.Size = new System.Drawing.Size(93, 20);
            this.lblTitulo2.TabIndex = 2;
            this.lblTitulo2.Text = " SOLIDÁRIA";
            this.lblTitulo2.UseWaitCursor = true;
            // 
            // lblSubTitulo
            // 
            this.lblSubTitulo.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblSubTitulo.AutoSize = true;
            this.lblSubTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubTitulo.ForeColor = System.Drawing.Color.Teal;
            this.lblSubTitulo.Location = new System.Drawing.Point(485, 199);
            this.lblSubTitulo.Name = "lblSubTitulo";
            this.lblSubTitulo.Size = new System.Drawing.Size(228, 16);
            this.lblSubTitulo.TabIndex = 3;
            this.lblSubTitulo.Text = "Sistema de Gestão de Doações";
            this.lblSubTitulo.UseWaitCursor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.groupBox1.BackColor = System.Drawing.SystemColors.Control;
            this.groupBox1.Controls.Add(this.linkCadastro);
            this.groupBox1.Controls.Add(this.bntEntrarLogin);
            this.groupBox1.Controls.Add(this.linkEsqueceu);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtSenhaLogin);
            this.groupBox1.Controls.Add(this.txtEmailLogin);
            this.groupBox1.Controls.Add(this.lblSenha);
            this.groupBox1.Controls.Add(this.lblEmail);
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.groupBox1.Location = new System.Drawing.Point(385, 245);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(426, 404);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Faça login para continuar";
            this.groupBox1.UseWaitCursor = true;
            // 
            // linkCadastro
            // 
            this.linkCadastro.AutoSize = true;
            this.linkCadastro.Location = new System.Drawing.Point(92, 328);
            this.linkCadastro.Name = "linkCadastro";
            this.linkCadastro.Size = new System.Drawing.Size(236, 16);
            this.linkCadastro.TabIndex = 7;
            this.linkCadastro.TabStop = true;
            this.linkCadastro.Text = "Não tem uma conta? Cadastre-se aqui";
            this.linkCadastro.UseWaitCursor = true;
            this.linkCadastro.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkCadastro_LinkClicked_1);
            // 
            // bntEntrarLogin
            // 
            this.bntEntrarLogin.BackColor = System.Drawing.Color.Teal;
            this.bntEntrarLogin.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bntEntrarLogin.ForeColor = System.Drawing.Color.White;
            this.bntEntrarLogin.Location = new System.Drawing.Point(57, 249);
            this.bntEntrarLogin.Name = "bntEntrarLogin";
            this.bntEntrarLogin.Size = new System.Drawing.Size(298, 31);
            this.bntEntrarLogin.TabIndex = 6;
            this.bntEntrarLogin.Text = "Entrar";
            this.bntEntrarLogin.UseVisualStyleBackColor = false;
            this.bntEntrarLogin.UseWaitCursor = true;
            this.bntEntrarLogin.Click += new System.EventHandler(this.bntEntrarLogin_Click_2);
            // 
            // linkEsqueceu
            // 
            this.linkEsqueceu.AutoSize = true;
            this.linkEsqueceu.Location = new System.Drawing.Point(227, 158);
            this.linkEsqueceu.Name = "linkEsqueceu";
            this.linkEsqueceu.Size = new System.Drawing.Size(126, 16);
            this.linkEsqueceu.TabIndex = 5;
            this.linkEsqueceu.TabStop = true;
            this.linkEsqueceu.Text = "Esqueceu a senha?";
            this.linkEsqueceu.UseWaitCursor = true;
            this.linkEsqueceu.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkEsqueceu_LinkClicked_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.Control;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Teal;
            this.label1.Location = new System.Drawing.Point(167, 158);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 20);
            this.label1.TabIndex = 4;
            this.label1.UseWaitCursor = true;
            // 
            // txtSenhaLogin
            // 
            this.txtSenhaLogin.Location = new System.Drawing.Point(56, 177);
            this.txtSenhaLogin.Name = "txtSenhaLogin";
            this.txtSenhaLogin.Size = new System.Drawing.Size(297, 22);
            this.txtSenhaLogin.TabIndex = 3;
            this.txtSenhaLogin.UseWaitCursor = true;
            // 
            // txtEmailLogin
            // 
            this.txtEmailLogin.Location = new System.Drawing.Point(56, 81);
            this.txtEmailLogin.Name = "txtEmailLogin";
            this.txtEmailLogin.Size = new System.Drawing.Size(298, 22);
            this.txtEmailLogin.TabIndex = 2;
            this.txtEmailLogin.UseWaitCursor = true;
            // 
            // lblSenha
            // 
            this.lblSenha.AutoSize = true;
            this.lblSenha.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSenha.Location = new System.Drawing.Point(53, 158);
            this.lblSenha.Name = "lblSenha";
            this.lblSenha.Size = new System.Drawing.Size(51, 16);
            this.lblSenha.TabIndex = 1;
            this.lblSenha.Text = "Senha";
            this.lblSenha.UseWaitCursor = true;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.Location = new System.Drawing.Point(54, 62);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(51, 16);
            this.lblEmail.TabIndex = 0;
            this.lblEmail.Text = "E-mail";
            this.lblEmail.UseWaitCursor = true;
            // 
            // lblRodape
            // 
            this.lblRodape.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblRodape.AutoSize = true;
            this.lblRodape.BackColor = System.Drawing.SystemColors.Control;
            this.lblRodape.ForeColor = System.Drawing.Color.Gray;
            this.lblRodape.Location = new System.Drawing.Point(438, 663);
            this.lblRodape.Name = "lblRodape";
            this.lblRodape.Size = new System.Drawing.Size(347, 16);
            this.lblRodape.TabIndex = 6;
            this.lblRodape.Text = "© 2025 Conexão Solidária - Todos os direitos reservados";
            this.lblRodape.UseWaitCursor = true;
            // 
            // pictureBox11
            // 
            this.pictureBox11.InitialImage = null;
            this.pictureBox11.Location = new System.Drawing.Point(480, 96);
            this.pictureBox11.Name = "pictureBox11";
            this.pictureBox11.Size = new System.Drawing.Size(73, 56);
            this.pictureBox11.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox11.TabIndex = 8;
            this.pictureBox11.TabStop = false;
            this.pictureBox11.UseWaitCursor = true;
            // 
            // FormLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1199, 716);
            this.Controls.Add(this.pictureBox11);
            this.Controls.Add(this.lblRodape);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblSubTitulo);
            this.Controls.Add(this.lblTitulo2);
            this.Controls.Add(this.lblTitulo);
            this.Name = "FormLogin";
            this.Text = " ";
            this.UseWaitCursor = true;
            this.Load += new System.EventHandler(this.Login_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox11)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void BntEntrarLogin_Click(object sender, System.EventArgs e)
        {
            throw new System.NotImplementedException();
        }

        #endregion
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblTitulo2;
        private System.Windows.Forms.Label lblSubTitulo;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtSenhaLogin;
        private System.Windows.Forms.TextBox txtEmailLogin;
        private System.Windows.Forms.Label lblSenha;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.LinkLabel linkEsqueceu;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.LinkLabel linkCadastro;
        private System.Windows.Forms.Button bntEntrarLogin;
        private System.Windows.Forms.Label lblRodape;
        private System.Windows.Forms.PictureBox pictureBox11;
    }
}
