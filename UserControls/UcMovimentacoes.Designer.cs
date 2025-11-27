namespace ConexaoSolidaria.UserControls
{
    partial class UcMovimentacoes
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

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UcMovimentacoes));
            this.label1 = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.panelTopControls = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnPesquisar = new System.Windows.Forms.Button();
            this.btnFiltrarPeriodo = new System.Windows.Forms.Button();
            this.txtPesquisar = new System.Windows.Forms.TextBox();
            this.txtBuscarMovimentacoes = new System.Windows.Forms.TextBox();
            this.panelEntradas = new System.Windows.Forms.Panel();
            this.lblEntradas = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelSaidas = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.lblSaidas = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.panelSaldo = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.lblSaldo = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.dataGridViewMovimentacoes = new System.Windows.Forms.DataGridView();
            this.panelTopControls.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panelEntradas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelSaidas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panelSaldo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMovimentacoes)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label1.Location = new System.Drawing.Point(20, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(457, 46);
            this.label1.TabIndex = 26;
            this.label1.Text = "Movimentações de Estoque";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitulo.Location = new System.Drawing.Point(24, 67);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(329, 23);
            this.lblSubtitulo.TabIndex = 27;
            this.lblSubtitulo.Text = "Histórico completo de entradas e saídas";
            // 
            // panelTopControls
            // 
            this.panelTopControls.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelTopControls.BackColor = System.Drawing.Color.White;
            this.panelTopControls.Controls.Add(this.panel1);
            this.panelTopControls.Controls.Add(this.txtBuscarMovimentacoes);
            this.panelTopControls.Location = new System.Drawing.Point(16, 109);
            this.panelTopControls.Name = "panelTopControls";
            this.panelTopControls.Size = new System.Drawing.Size(1135, 60);
            this.panelTopControls.TabIndex = 28;
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.btnPesquisar);
            this.panel1.Controls.Add(this.btnFiltrarPeriodo);
            this.panel1.Controls.Add(this.txtPesquisar);
            this.panel1.Location = new System.Drawing.Point(8, 8);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1115, 60);
            this.panel1.TabIndex = 24;
            // 
            // btnPesquisar
            // 
            this.btnPesquisar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPesquisar.Location = new System.Drawing.Point(366, 13);
            this.btnPesquisar.Name = "btnPesquisar";
            this.btnPesquisar.Size = new System.Drawing.Size(116, 36);
            this.btnPesquisar.TabIndex = 4;
            this.btnPesquisar.Text = "Pesquisar";
            this.btnPesquisar.UseVisualStyleBackColor = true;
            this.btnPesquisar.Click += new System.EventHandler(this.btnPesquisar_Click_1);
            // 
            // btnFiltrarPeriodo
            // 
            this.btnFiltrarPeriodo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFiltrarPeriodo.BackColor = System.Drawing.Color.White;
            this.btnFiltrarPeriodo.FlatAppearance.BorderSize = 0;
            this.btnFiltrarPeriodo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFiltrarPeriodo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFiltrarPeriodo.ForeColor = System.Drawing.Color.Black;
            this.btnFiltrarPeriodo.Image = ((System.Drawing.Image)(resources.GetObject("btnFiltrarPeriodo.Image")));
            this.btnFiltrarPeriodo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFiltrarPeriodo.Location = new System.Drawing.Point(891, 7);
            this.btnFiltrarPeriodo.Name = "btnFiltrarPeriodo";
            this.btnFiltrarPeriodo.Size = new System.Drawing.Size(221, 38);
            this.btnFiltrarPeriodo.TabIndex = 2;
            this.btnFiltrarPeriodo.Text = "  Filtrar por Periodo";
            this.btnFiltrarPeriodo.UseVisualStyleBackColor = false;
            // 
            // txtPesquisar
            // 
            this.txtPesquisar.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPesquisar.ForeColor = System.Drawing.Color.Gray;
            this.txtPesquisar.Location = new System.Drawing.Point(10, 15);
            this.txtPesquisar.Name = "txtPesquisar";
            this.txtPesquisar.Size = new System.Drawing.Size(350, 30);
            this.txtPesquisar.TabIndex = 3;
            this.txtPesquisar.Text = "🔎 Buscar produtos...";
            // 
            // txtBuscarMovimentacoes
            // 
            this.txtBuscarMovimentacoes.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBuscarMovimentacoes.ForeColor = System.Drawing.Color.Gray;
            this.txtBuscarMovimentacoes.Location = new System.Drawing.Point(10, 15);
            this.txtBuscarMovimentacoes.Name = "txtBuscarMovimentacoes";
            this.txtBuscarMovimentacoes.Size = new System.Drawing.Size(350, 30);
            this.txtBuscarMovimentacoes.TabIndex = 3;
            this.txtBuscarMovimentacoes.Text = "🔎 Buscar Movimentações";
            // 
            // panelEntradas
            // 
            this.panelEntradas.BackColor = System.Drawing.Color.MintCream;
            this.panelEntradas.Controls.Add(this.lblEntradas);
            this.panelEntradas.Controls.Add(this.label5);
            this.panelEntradas.Controls.Add(this.label2);
            this.panelEntradas.Controls.Add(this.pictureBox1);
            this.panelEntradas.Location = new System.Drawing.Point(16, 193);
            this.panelEntradas.Name = "panelEntradas";
            this.panelEntradas.Size = new System.Drawing.Size(345, 158);
            this.panelEntradas.TabIndex = 29;
            // 
            // lblEntradas
            // 
            this.lblEntradas.AutoSize = true;
            this.lblEntradas.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEntradas.Location = new System.Drawing.Point(28, 83);
            this.lblEntradas.Name = "lblEntradas";
            this.lblEntradas.Size = new System.Drawing.Size(20, 23);
            this.lblEntradas.TabIndex = 33;
            this.lblEntradas.Text = "0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(54, 83);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(82, 23);
            this.label5.TabIndex = 35;
            this.label5.Text = "unidades";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(6, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(211, 32);
            this.label2.TabIndex = 32;
            this.label2.Text = "Total de Entradas";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(243, 60);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(94, 95);
            this.pictureBox1.TabIndex = 31;
            this.pictureBox1.TabStop = false;
            // 
            // panelSaidas
            // 
            this.panelSaidas.BackColor = System.Drawing.Color.LavenderBlush;
            this.panelSaidas.Controls.Add(this.label6);
            this.panelSaidas.Controls.Add(this.lblSaidas);
            this.panelSaidas.Controls.Add(this.label3);
            this.panelSaidas.Controls.Add(this.pictureBox2);
            this.panelSaidas.Location = new System.Drawing.Point(399, 193);
            this.panelSaidas.Name = "panelSaidas";
            this.panelSaidas.Size = new System.Drawing.Size(348, 158);
            this.panelSaidas.TabIndex = 30;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(46, 83);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(82, 23);
            this.label6.TabIndex = 36;
            this.label6.Text = "unidades";
            // 
            // lblSaidas
            // 
            this.lblSaidas.AutoSize = true;
            this.lblSaidas.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSaidas.Location = new System.Drawing.Point(20, 83);
            this.lblSaidas.Name = "lblSaidas";
            this.lblSaidas.Size = new System.Drawing.Size(20, 23);
            this.lblSaidas.TabIndex = 34;
            this.lblSaidas.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(3, 10);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(184, 32);
            this.label3.TabIndex = 33;
            this.label3.Text = "Total de Saídas";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(241, 67);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(104, 88);
            this.pictureBox2.TabIndex = 32;
            this.pictureBox2.TabStop = false;
            // 
            // panelSaldo
            // 
            this.panelSaldo.BackColor = System.Drawing.Color.MediumAquamarine;
            this.panelSaldo.Controls.Add(this.label7);
            this.panelSaldo.Controls.Add(this.lblSaldo);
            this.panelSaldo.Controls.Add(this.label4);
            this.panelSaldo.Controls.Add(this.pictureBox3);
            this.panelSaldo.Location = new System.Drawing.Point(809, 193);
            this.panelSaldo.Name = "panelSaldo";
            this.panelSaldo.Size = new System.Drawing.Size(342, 158);
            this.panelSaldo.TabIndex = 30;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(56, 92);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(82, 23);
            this.label7.TabIndex = 37;
            this.label7.Text = "unidades";
            // 
            // lblSaldo
            // 
            this.lblSaldo.AutoSize = true;
            this.lblSaldo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSaldo.Location = new System.Drawing.Point(30, 92);
            this.lblSaldo.Name = "lblSaldo";
            this.lblSaldo.Size = new System.Drawing.Size(20, 23);
            this.lblSaldo.TabIndex = 35;
            this.lblSaldo.Text = "0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(3, 10);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(145, 32);
            this.label4.TabIndex = 34;
            this.label4.Text = "Saldo Atual";
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(232, 67);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(98, 76);
            this.pictureBox3.TabIndex = 33;
            this.pictureBox3.TabStop = false;
            // 
            // dataGridViewMovimentacoes
            // 
            this.dataGridViewMovimentacoes.AllowUserToAddRows = false;
            this.dataGridViewMovimentacoes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewMovimentacoes.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewMovimentacoes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewMovimentacoes.Location = new System.Drawing.Point(16, 367);
            this.dataGridViewMovimentacoes.MultiSelect = false;
            this.dataGridViewMovimentacoes.Name = "dataGridViewMovimentacoes";
            this.dataGridViewMovimentacoes.ReadOnly = true;
            this.dataGridViewMovimentacoes.RowHeadersWidth = 51;
            this.dataGridViewMovimentacoes.RowTemplate.Height = 24;
            this.dataGridViewMovimentacoes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewMovimentacoes.Size = new System.Drawing.Size(1069, 313);
            this.dataGridViewMovimentacoes.TabIndex = 31;
            // 
            // UcMovimentacoes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dataGridViewMovimentacoes);
            this.Controls.Add(this.panelSaldo);
            this.Controls.Add(this.panelSaidas);
            this.Controls.Add(this.panelEntradas);
            this.Controls.Add(this.panelTopControls);
            this.Controls.Add(this.lblSubtitulo);
            this.Controls.Add(this.label1);
            this.Name = "UcMovimentacoes";
            this.Size = new System.Drawing.Size(1222, 692);
            this.panelTopControls.ResumeLayout(false);
            this.panelTopControls.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panelEntradas.ResumeLayout(false);
            this.panelEntradas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelSaidas.ResumeLayout(false);
            this.panelSaidas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panelSaldo.ResumeLayout(false);
            this.panelSaldo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMovimentacoes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Panel panelTopControls;
        private System.Windows.Forms.TextBox txtBuscarMovimentacoes;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnFiltrarPeriodo;
        private System.Windows.Forms.TextBox txtPesquisar;
        private System.Windows.Forms.Panel panelEntradas;
        private System.Windows.Forms.Panel panelSaidas;
        private System.Windows.Forms.Panel panelSaldo;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Label lblEntradas;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblSaidas;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblSaldo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnPesquisar;
        private System.Windows.Forms.DataGridView dataGridViewMovimentacoes;
    }
}
