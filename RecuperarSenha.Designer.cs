namespace Conexao_Solidaria
{
    partial class RecuperarSenha
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.linkVoltarLogin = new System.Windows.Forms.LinkLabel();
            this.bntEnviarInstrucoes = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txtEmailRecuperarSenha = new System.Windows.Forms.TextBox();
            this.lblEmailRecuperarSenha = new System.Windows.Forms.Label();
            this.lblRodape = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(204, 193);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 16);
            this.label1.TabIndex = 13;
            this.label1.Text = "Recuperar Senha";
            this.label1.UseWaitCursor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.SystemColors.Control;
            this.groupBox2.Controls.Add(this.linkVoltarLogin);
            this.groupBox2.Controls.Add(this.bntEnviarInstrucoes);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.txtEmailRecuperarSenha);
            this.groupBox2.Controls.Add(this.lblEmailRecuperarSenha);
            this.groupBox2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.groupBox2.Location = new System.Drawing.Point(49, 179);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(426, 252);
            this.groupBox2.TabIndex = 15;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Digite seu e-mail para receber instruções";
            this.groupBox2.UseWaitCursor = true;
            // 
            // linkVoltarLogin
            // 
            this.linkVoltarLogin.AutoSize = true;
            this.linkVoltarLogin.Location = new System.Drawing.Point(145, 208);
            this.linkVoltarLogin.Name = "linkVoltarLogin";
            this.linkVoltarLogin.Size = new System.Drawing.Size(116, 16);
            this.linkVoltarLogin.TabIndex = 7;
            this.linkVoltarLogin.TabStop = true;
            this.linkVoltarLogin.Text = "Voltar para o login";
            this.linkVoltarLogin.UseWaitCursor = true;
            this.linkVoltarLogin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkVoltarLogin_LinkClicked);
            // 
            // bntEnviarInstrucoes
            // 
            this.bntEnviarInstrucoes.BackColor = System.Drawing.Color.Teal;
            this.bntEnviarInstrucoes.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bntEnviarInstrucoes.ForeColor = System.Drawing.Color.White;
            this.bntEnviarInstrucoes.Location = new System.Drawing.Point(58, 134);
            this.bntEnviarInstrucoes.Name = "bntEnviarInstrucoes";
            this.bntEnviarInstrucoes.Size = new System.Drawing.Size(298, 31);
            this.bntEnviarInstrucoes.TabIndex = 6;
            this.bntEnviarInstrucoes.Text = "Enviar instruções";
            this.bntEnviarInstrucoes.UseVisualStyleBackColor = false;
            this.bntEnviarInstrucoes.UseWaitCursor = true;
            this.bntEnviarInstrucoes.Click += new System.EventHandler(this.bntEnviarInstrucoes_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.Control;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Teal;
            this.label2.Location = new System.Drawing.Point(170, 94);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 20);
            this.label2.TabIndex = 4;
            this.label2.UseWaitCursor = true;
            // 
            // txtEmailRecuperarSenha
            // 
            this.txtEmailRecuperarSenha.Location = new System.Drawing.Point(58, 69);
            this.txtEmailRecuperarSenha.Name = "txtEmailRecuperarSenha";
            this.txtEmailRecuperarSenha.Size = new System.Drawing.Size(298, 22);
            this.txtEmailRecuperarSenha.TabIndex = 2;
            this.txtEmailRecuperarSenha.UseWaitCursor = true;
            // 
            // lblEmailRecuperarSenha
            // 
            this.lblEmailRecuperarSenha.AutoSize = true;
            this.lblEmailRecuperarSenha.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmailRecuperarSenha.Location = new System.Drawing.Point(55, 50);
            this.lblEmailRecuperarSenha.Name = "lblEmailRecuperarSenha";
            this.lblEmailRecuperarSenha.Size = new System.Drawing.Size(51, 16);
            this.lblEmailRecuperarSenha.TabIndex = 0;
            this.lblEmailRecuperarSenha.Text = "E-mail";
            this.lblEmailRecuperarSenha.UseWaitCursor = true;
            // 
            // lblRodape
            // 
            this.lblRodape.AutoSize = true;
            this.lblRodape.BackColor = System.Drawing.SystemColors.Control;
            this.lblRodape.ForeColor = System.Drawing.Color.Gray;
            this.lblRodape.Location = new System.Drawing.Point(89, 461);
            this.lblRodape.Name = "lblRodape";
            this.lblRodape.Size = new System.Drawing.Size(347, 16);
            this.lblRodape.TabIndex = 16;
            this.lblRodape.Text = "© 2025 Conexão Solidária - Todos os direitos reservados";
            this.lblRodape.UseWaitCursor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Teal;
            this.label3.Location = new System.Drawing.Point(154, 136);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(228, 16);
            this.label3.TabIndex = 19;
            this.label3.Text = "Sistema de Gestão de Doações";
            this.label3.UseWaitCursor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.Control;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Teal;
            this.label4.Location = new System.Drawing.Point(239, 76);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(93, 20);
            this.label4.TabIndex = 18;
            this.label4.Text = " SOLIDÁRIA";
            this.label4.UseWaitCursor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(237, 38);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(108, 28);
            this.label5.TabIndex = 17;
            this.label5.Text = "CONEXÃO";
            this.label5.UseWaitCursor = true;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(106, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(113, 103);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 20;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.UseWaitCursor = true;
            // 
            // RecuperarSenha
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(556, 544);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblRodape);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.label1);
            this.Name = "RecuperarSenha";
            this.Text = "Recuperar Senha";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.RecuperarSenha_FormClosed);
            this.Load += new System.EventHandler(this.RecuperarSenha_Load);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button bntEnviarInstrucoes;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtEmailRecuperarSenha;
        private System.Windows.Forms.Label lblEmailRecuperarSenha;
        private System.Windows.Forms.Label lblRodape;
        private System.Windows.Forms.LinkLabel linkVoltarLogin;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}