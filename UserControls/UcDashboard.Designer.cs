namespace ConexaoSolidaria.UserControls
{
    partial class UcDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Designer

        private void InitializeComponent()
        {
            this.pnlRoot = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.pnlCards = new System.Windows.Forms.Panel();
            this.listViewMaisDoados = new System.Windows.Forms.ListView();
            this.Produtos = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Quantidade = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.listViewAtividades = new System.Windows.Forms.ListView();
            this.Atividades = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.horas = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.flowAtividades = new System.Windows.Forms.FlowLayoutPanel();
            this.flowProdutosDoados = new System.Windows.Forms.FlowLayoutPanel();
            this.cardDoacoes = new System.Windows.Forms.Panel();
            this.lblDoacoesCrescimento = new System.Windows.Forms.Label();
            this.lblDoacoesNumero = new System.Windows.Forms.Label();
            this.lblDoacoesTitulo = new System.Windows.Forms.Label();
            this.cardDoadores = new System.Windows.Forms.Panel();
            this.lblDoadoresCrescimento = new System.Windows.Forms.Label();
            this.lblDoadoresNumero = new System.Windows.Forms.Label();
            this.lblDoadoresTitulo = new System.Windows.Forms.Label();
            this.cardProdutos = new System.Windows.Forms.Panel();
            this.lblProdutosCrescimento = new System.Windows.Forms.Label();
            this.lblProdutosNumero = new System.Windows.Forms.Label();
            this.lblProdutosTitulo = new System.Windows.Forms.Label();
            this.pnlRoot.SuspendLayout();
            this.panel1.SuspendLayout();
            this.pnlCards.SuspendLayout();
            this.cardDoacoes.SuspendLayout();
            this.cardDoadores.SuspendLayout();
            this.cardProdutos.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlRoot
            // 
            this.pnlRoot.BackColor = System.Drawing.Color.White;
            this.pnlRoot.Controls.Add(this.panel1);
            this.pnlRoot.Controls.Add(this.pnlCards);
            this.pnlRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRoot.Location = new System.Drawing.Point(0, 0);
            this.pnlRoot.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlRoot.Name = "pnlRoot";
            this.pnlRoot.Size = new System.Drawing.Size(1161, 633);
            this.pnlRoot.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblTitulo);
            this.panel1.Controls.Add(this.lblSubtitulo);
            this.panel1.Location = new System.Drawing.Point(6, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1155, 111);
            this.panel1.TabIndex = 21;
            // 
            // lblTitulo
            // 
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblTitulo.Location = new System.Drawing.Point(21, 19);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(280, 48);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Dashboard";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitulo.Location = new System.Drawing.Point(25, 67);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(268, 28);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Visão geral das atividades";
            // 
            // pnlCards
            // 
            this.pnlCards.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlCards.Controls.Add(this.listViewMaisDoados);
            this.pnlCards.Controls.Add(this.listViewAtividades);
            this.pnlCards.Controls.Add(this.flowAtividades);
            this.pnlCards.Controls.Add(this.flowProdutosDoados);
            this.pnlCards.Controls.Add(this.cardDoacoes);
            this.pnlCards.Controls.Add(this.cardDoadores);
            this.pnlCards.Controls.Add(this.cardProdutos);
            this.pnlCards.Location = new System.Drawing.Point(6, 119);
            this.pnlCards.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlCards.Name = "pnlCards";
            this.pnlCards.Size = new System.Drawing.Size(1155, 512);
            this.pnlCards.TabIndex = 2;
            // 
            // listViewMaisDoados
            // 
            this.listViewMaisDoados.BackColor = System.Drawing.Color.SeaShell;
            this.listViewMaisDoados.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listViewMaisDoados.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Produtos,
            this.Quantidade});
            this.listViewMaisDoados.FullRowSelect = true;
            this.listViewMaisDoados.HideSelection = false;
            this.listViewMaisDoados.Location = new System.Drawing.Point(589, 227);
            this.listViewMaisDoados.Name = "listViewMaisDoados";
            this.listViewMaisDoados.Size = new System.Drawing.Size(598, 287);
            this.listViewMaisDoados.TabIndex = 9;
            this.listViewMaisDoados.UseCompatibleStateImageBehavior = false;
            this.listViewMaisDoados.View = System.Windows.Forms.View.Details;
            // 
            // Produtos
            // 
            this.Produtos.Text = "Produtos";
            this.Produtos.Width = 300;
            // 
            // Quantidade
            // 
            this.Quantidade.Text = "Quantidade";
            this.Quantidade.Width = 100;
            // 
            // listViewAtividades
            // 
            this.listViewAtividades.BackColor = System.Drawing.Color.SeaShell;
            this.listViewAtividades.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listViewAtividades.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Atividades,
            this.horas});
            this.listViewAtividades.FullRowSelect = true;
            this.listViewAtividades.HideSelection = false;
            this.listViewAtividades.Location = new System.Drawing.Point(-6, 227);
            this.listViewAtividades.Name = "listViewAtividades";
            this.listViewAtividades.Size = new System.Drawing.Size(575, 287);
            this.listViewAtividades.TabIndex = 8;
            this.listViewAtividades.UseCompatibleStateImageBehavior = false;
            this.listViewAtividades.View = System.Windows.Forms.View.Details;
            // 
            // Atividades
            // 
            this.Atividades.Text = "Atividades";
            this.Atividades.Width = 350;
            // 
            // horas
            // 
            this.horas.Text = "Horas";
            this.horas.Width = 100;
            // 
            // flowAtividades
            // 
            this.flowAtividades.AutoSize = true;
            this.flowAtividades.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowAtividades.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowAtividades.Location = new System.Drawing.Point(15, 221);
            this.flowAtividades.Name = "flowAtividades";
            this.flowAtividades.Size = new System.Drawing.Size(0, 0);
            this.flowAtividades.TabIndex = 5;
            // 
            // flowProdutosDoados
            // 
            this.flowProdutosDoados.AutoSize = true;
            this.flowProdutosDoados.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowProdutosDoados.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowProdutosDoados.Location = new System.Drawing.Point(569, 221);
            this.flowProdutosDoados.Name = "flowProdutosDoados";
            this.flowProdutosDoados.Size = new System.Drawing.Size(0, 0);
            this.flowProdutosDoados.TabIndex = 4;
            this.flowProdutosDoados.WrapContents = false;
            // 
            // cardDoacoes
            // 
            this.cardDoacoes.BackColor = System.Drawing.Color.SeaGreen;
            this.cardDoacoes.Controls.Add(this.lblDoacoesCrescimento);
            this.cardDoacoes.Controls.Add(this.lblDoacoesNumero);
            this.cardDoacoes.Controls.Add(this.lblDoacoesTitulo);
            this.cardDoacoes.Location = new System.Drawing.Point(788, 13);
            this.cardDoacoes.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cardDoacoes.Name = "cardDoacoes";
            this.cardDoacoes.Size = new System.Drawing.Size(331, 139);
            this.cardDoacoes.TabIndex = 2;
            // 
            // lblDoacoesCrescimento
            // 
            this.lblDoacoesCrescimento.ForeColor = System.Drawing.Color.White;
            this.lblDoacoesCrescimento.Location = new System.Drawing.Point(15, 102);
            this.lblDoacoesCrescimento.Name = "lblDoacoesCrescimento";
            this.lblDoacoesCrescimento.Size = new System.Drawing.Size(150, 18);
            this.lblDoacoesCrescimento.TabIndex = 2;
            this.lblDoacoesCrescimento.Text = "+0% este mês";
            // 
            // lblDoacoesNumero
            // 
            this.lblDoacoesNumero.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblDoacoesNumero.ForeColor = System.Drawing.Color.White;
            this.lblDoacoesNumero.Location = new System.Drawing.Point(15, 44);
            this.lblDoacoesNumero.Name = "lblDoacoesNumero";
            this.lblDoacoesNumero.Size = new System.Drawing.Size(150, 48);
            this.lblDoacoesNumero.TabIndex = 1;
            this.lblDoacoesNumero.Text = "0";
            // 
            // lblDoacoesTitulo
            // 
            this.lblDoacoesTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblDoacoesTitulo.ForeColor = System.Drawing.Color.White;
            this.lblDoacoesTitulo.Location = new System.Drawing.Point(15, 12);
            this.lblDoacoesTitulo.Name = "lblDoacoesTitulo";
            this.lblDoacoesTitulo.Size = new System.Drawing.Size(192, 26);
            this.lblDoacoesTitulo.TabIndex = 0;
            this.lblDoacoesTitulo.Text = "Total de Doações";
            // 
            // cardDoadores
            // 
            this.cardDoadores.BackColor = System.Drawing.Color.DarkOrange;
            this.cardDoadores.Controls.Add(this.lblDoadoresCrescimento);
            this.cardDoadores.Controls.Add(this.lblDoadoresNumero);
            this.cardDoadores.Controls.Add(this.lblDoadoresTitulo);
            this.cardDoadores.Location = new System.Drawing.Point(404, 13);
            this.cardDoadores.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cardDoadores.Name = "cardDoadores";
            this.cardDoadores.Size = new System.Drawing.Size(331, 139);
            this.cardDoadores.TabIndex = 1;
            // 
            // lblDoadoresCrescimento
            // 
            this.lblDoadoresCrescimento.ForeColor = System.Drawing.Color.White;
            this.lblDoadoresCrescimento.Location = new System.Drawing.Point(15, 102);
            this.lblDoadoresCrescimento.Name = "lblDoadoresCrescimento";
            this.lblDoadoresCrescimento.Size = new System.Drawing.Size(150, 18);
            this.lblDoadoresCrescimento.TabIndex = 2;
            this.lblDoadoresCrescimento.Text = "+0 novos";
            // 
            // lblDoadoresNumero
            // 
            this.lblDoadoresNumero.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblDoadoresNumero.ForeColor = System.Drawing.Color.White;
            this.lblDoadoresNumero.Location = new System.Drawing.Point(15, 44);
            this.lblDoadoresNumero.Name = "lblDoadoresNumero";
            this.lblDoadoresNumero.Size = new System.Drawing.Size(150, 48);
            this.lblDoadoresNumero.TabIndex = 1;
            this.lblDoadoresNumero.Text = "0";
            // 
            // lblDoadoresTitulo
            // 
            this.lblDoadoresTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblDoadoresTitulo.ForeColor = System.Drawing.Color.White;
            this.lblDoadoresTitulo.Location = new System.Drawing.Point(15, 12);
            this.lblDoadoresTitulo.Name = "lblDoadoresTitulo";
            this.lblDoadoresTitulo.Size = new System.Drawing.Size(214, 26);
            this.lblDoadoresTitulo.TabIndex = 0;
            this.lblDoadoresTitulo.Text = "Total de Doadores";
            // 
            // cardProdutos
            // 
            this.cardProdutos.BackColor = System.Drawing.Color.Teal;
            this.cardProdutos.Controls.Add(this.lblProdutosCrescimento);
            this.cardProdutos.Controls.Add(this.lblProdutosNumero);
            this.cardProdutos.Controls.Add(this.lblProdutosTitulo);
            this.cardProdutos.Location = new System.Drawing.Point(29, 13);
            this.cardProdutos.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cardProdutos.Name = "cardProdutos";
            this.cardProdutos.Size = new System.Drawing.Size(331, 139);
            this.cardProdutos.TabIndex = 0;
            // 
            // lblProdutosCrescimento
            // 
            this.lblProdutosCrescimento.ForeColor = System.Drawing.Color.White;
            this.lblProdutosCrescimento.Location = new System.Drawing.Point(22, 102);
            this.lblProdutosCrescimento.Name = "lblProdutosCrescimento";
            this.lblProdutosCrescimento.Size = new System.Drawing.Size(150, 18);
            this.lblProdutosCrescimento.TabIndex = 2;
            this.lblProdutosCrescimento.Text = "+0% este mês";
            // 
            // lblProdutosNumero
            // 
            this.lblProdutosNumero.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblProdutosNumero.ForeColor = System.Drawing.Color.White;
            this.lblProdutosNumero.Location = new System.Drawing.Point(15, 38);
            this.lblProdutosNumero.Name = "lblProdutosNumero";
            this.lblProdutosNumero.Size = new System.Drawing.Size(150, 48);
            this.lblProdutosNumero.TabIndex = 1;
            this.lblProdutosNumero.Text = "0";
            // 
            // lblProdutosTitulo
            // 
            this.lblProdutosTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblProdutosTitulo.ForeColor = System.Drawing.Color.White;
            this.lblProdutosTitulo.Location = new System.Drawing.Point(20, 12);
            this.lblProdutosTitulo.Name = "lblProdutosTitulo";
            this.lblProdutosTitulo.Size = new System.Drawing.Size(192, 26);
            this.lblProdutosTitulo.TabIndex = 0;
            this.lblProdutosTitulo.Text = "Total de Produtos";
            // 
            // UcDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlRoot);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "UcDashboard";
            this.Size = new System.Drawing.Size(1161, 633);
            this.pnlRoot.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.pnlCards.ResumeLayout(false);
            this.pnlCards.PerformLayout();
            this.cardDoacoes.ResumeLayout(false);
            this.cardDoadores.ResumeLayout(false);
            this.cardProdutos.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlRoot;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnlCards;
        private System.Windows.Forms.FlowLayoutPanel flowAtividades;
        private System.Windows.Forms.FlowLayoutPanel flowProdutosDoados;
        private System.Windows.Forms.Panel cardDoacoes;
        private System.Windows.Forms.Label lblDoacoesCrescimento;
        private System.Windows.Forms.Label lblDoacoesNumero;
        private System.Windows.Forms.Label lblDoacoesTitulo;
        private System.Windows.Forms.Panel cardDoadores;
        private System.Windows.Forms.Label lblDoadoresCrescimento;
        private System.Windows.Forms.Label lblDoadoresNumero;
        private System.Windows.Forms.Label lblDoadoresTitulo;
        private System.Windows.Forms.Panel cardProdutos;
        private System.Windows.Forms.Label lblProdutosCrescimento;
        private System.Windows.Forms.Label lblProdutosNumero;
        private System.Windows.Forms.Label lblProdutosTitulo;
        private System.Windows.Forms.ListView listViewMaisDoados;
        private System.Windows.Forms.ListView listViewAtividades;
        private System.Windows.Forms.ColumnHeader Produtos;
        private System.Windows.Forms.ColumnHeader Quantidade;
        private System.Windows.Forms.ColumnHeader Atividades;
        private System.Windows.Forms.ColumnHeader horas;
    }
}
