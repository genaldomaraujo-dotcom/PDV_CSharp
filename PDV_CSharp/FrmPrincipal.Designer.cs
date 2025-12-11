using System.Drawing;
using System.Windows.Forms;

namespace PDV_CSharp
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.cadastrosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.produtosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clientesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.usuáriosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fornecedoresToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.insumosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.vendasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.vendasToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.caixaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.abrirCaixaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.movimentaçõesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hitoricoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.relatóriosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.vendasToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.vendasPToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.relatorioFinanceiroToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.criarReceitaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.panelSide = new System.Windows.Forms.Panel();
            this.cardCaixa = new System.Windows.Forms.Panel();
            this.cardEntradas = new System.Windows.Forms.Panel();
            this.cardSaidas = new System.Windows.Forms.Panel();
            this.cardVendas = new System.Windows.Forms.Panel();
            this.cardSaldo = new System.Windows.Forms.Panel();
            this.lblCardCaixaTitle = new System.Windows.Forms.Label();
            this.lblCardCaixaValue = new System.Windows.Forms.Label();
            this.lblCardEntradasTitle = new System.Windows.Forms.Label();
            this.lblCardEntradasValue = new System.Windows.Forms.Label();
            this.lblCardSaidasTitle = new System.Windows.Forms.Label();
            this.lblCardSaidasValue = new System.Windows.Forms.Label();
            this.lblCardVendasTitle = new System.Windows.Forms.Label();
            this.lblCardVendasValue = new System.Windows.Forms.Label();
            this.lblCardSaldoTitle = new System.Windows.Forms.Label();
            this.lblCardSaldoValue = new System.Windows.Forms.Label();
            this.FecharCaixaToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.panelSide.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cadastrosToolStripMenuItem,
            this.vendasToolStripMenuItem,
            this.caixaToolStripMenuItem,
            this.relatóriosToolStripMenuItem,
            this.toolStripMenuItem1});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1300, 29);
            this.menuStrip1.TabIndex = 2;
            // 
            // cadastrosToolStripMenuItem
            // 
            this.cadastrosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.produtosToolStripMenuItem,
            this.clientesToolStripMenuItem,
            this.usuáriosToolStripMenuItem,
            this.fornecedoresToolStripMenuItem,
            this.insumosToolStripMenuItem});
            this.cadastrosToolStripMenuItem.Name = "cadastrosToolStripMenuItem";
            this.cadastrosToolStripMenuItem.Size = new System.Drawing.Size(96, 25);
            this.cadastrosToolStripMenuItem.Text = "Cadastros";
            // 
            // produtosToolStripMenuItem
            // 
            this.produtosToolStripMenuItem.Name = "produtosToolStripMenuItem";
            this.produtosToolStripMenuItem.Size = new System.Drawing.Size(182, 26);
            this.produtosToolStripMenuItem.Text = "Produtos";
            this.produtosToolStripMenuItem.Click += new System.EventHandler(this.produtosToolStripMenuItem_Click_1);
            // 
            // clientesToolStripMenuItem
            // 
            this.clientesToolStripMenuItem.Name = "clientesToolStripMenuItem";
            this.clientesToolStripMenuItem.Size = new System.Drawing.Size(182, 26);
            this.clientesToolStripMenuItem.Text = "Clientes";
            this.clientesToolStripMenuItem.Click += new System.EventHandler(this.clientesToolStripMenuItem_Click_1);
            // 
            // usuáriosToolStripMenuItem
            // 
            this.usuáriosToolStripMenuItem.Name = "usuáriosToolStripMenuItem";
            this.usuáriosToolStripMenuItem.Size = new System.Drawing.Size(182, 26);
            this.usuáriosToolStripMenuItem.Text = "Usuários";
            this.usuáriosToolStripMenuItem.Click += new System.EventHandler(this.usuáriosToolStripMenuItem_Click_1);
            // 
            // fornecedoresToolStripMenuItem
            // 
            this.fornecedoresToolStripMenuItem.Name = "fornecedoresToolStripMenuItem";
            this.fornecedoresToolStripMenuItem.Size = new System.Drawing.Size(182, 26);
            this.fornecedoresToolStripMenuItem.Text = "Fornecedores";
            this.fornecedoresToolStripMenuItem.Click += new System.EventHandler(this.fornecedoresToolStripMenuItem_Click_1);
            // 
            // insumosToolStripMenuItem
            // 
            this.insumosToolStripMenuItem.Name = "insumosToolStripMenuItem";
            this.insumosToolStripMenuItem.Size = new System.Drawing.Size(182, 26);
            this.insumosToolStripMenuItem.Text = "Insumos";
            this.insumosToolStripMenuItem.Click += new System.EventHandler(this.insumosToolStripMenuItem_Click);
            // 
            // vendasToolStripMenuItem
            // 
            this.vendasToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.vendasToolStripMenuItem1});
            this.vendasToolStripMenuItem.Name = "vendasToolStripMenuItem";
            this.vendasToolStripMenuItem.Size = new System.Drawing.Size(77, 25);
            this.vendasToolStripMenuItem.Text = "Vendas";
            // 
            // vendasToolStripMenuItem1
            // 
            this.vendasToolStripMenuItem1.Name = "vendasToolStripMenuItem1";
            this.vendasToolStripMenuItem1.Size = new System.Drawing.Size(200, 26);
            this.vendasToolStripMenuItem1.Text = "Registrar Venda";
            this.vendasToolStripMenuItem1.Click += new System.EventHandler(this.vendasToolStripMenuItem1_Click_1);
            // 
            // caixaToolStripMenuItem
            // 
            this.caixaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FecharCaixaToolStripMenuItem2,
            this.abrirCaixaToolStripMenuItem,
            this.movimentaçõesToolStripMenuItem,
            this.hitoricoToolStripMenuItem});
            this.caixaToolStripMenuItem.Name = "caixaToolStripMenuItem";
            this.caixaToolStripMenuItem.Size = new System.Drawing.Size(64, 25);
            this.caixaToolStripMenuItem.Text = "Caixa";
            // 
            // abrirCaixaToolStripMenuItem
            // 
            this.abrirCaixaToolStripMenuItem.Name = "abrirCaixaToolStripMenuItem";
            this.abrirCaixaToolStripMenuItem.Size = new System.Drawing.Size(225, 26);
            this.abrirCaixaToolStripMenuItem.Text = "Abrir Caixa";
            this.abrirCaixaToolStripMenuItem.Click += new System.EventHandler(this.abrirCaixaToolStripMenuItem_Click_1);
            // 
            // movimentaçõesToolStripMenuItem
            // 
            this.movimentaçõesToolStripMenuItem.Name = "movimentaçõesToolStripMenuItem";
            this.movimentaçõesToolStripMenuItem.Size = new System.Drawing.Size(225, 26);
            this.movimentaçõesToolStripMenuItem.Text = "Movimentações";
            this.movimentaçõesToolStripMenuItem.Click += new System.EventHandler(this.movimentaçõesToolStripMenuItem_Click_1);
            // 
            // hitoricoToolStripMenuItem
            // 
            this.hitoricoToolStripMenuItem.Name = "hitoricoToolStripMenuItem";
            this.hitoricoToolStripMenuItem.Size = new System.Drawing.Size(225, 26);
            this.hitoricoToolStripMenuItem.Text = "Histórico de Caixas";
            this.hitoricoToolStripMenuItem.Click += new System.EventHandler(this.hitoricoToolStripMenuItem_Click_1);
            // 
            // relatóriosToolStripMenuItem
            // 
            this.relatóriosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.vendasToolStripMenuItem2,
            this.vendasPToolStripMenuItem,
            this.relatorioFinanceiroToolStripMenuItem});
            this.relatóriosToolStripMenuItem.Name = "relatóriosToolStripMenuItem";
            this.relatóriosToolStripMenuItem.Size = new System.Drawing.Size(99, 25);
            this.relatóriosToolStripMenuItem.Text = "Relatórios";
            // 
            // vendasToolStripMenuItem2
            // 
            this.vendasToolStripMenuItem2.Name = "vendasToolStripMenuItem2";
            this.vendasToolStripMenuItem2.Size = new System.Drawing.Size(223, 26);
            this.vendasToolStripMenuItem2.Text = "Vendas";
            // 
            // vendasPToolStripMenuItem
            // 
            this.vendasPToolStripMenuItem.Name = "vendasPToolStripMenuItem";
            this.vendasPToolStripMenuItem.Size = new System.Drawing.Size(223, 26);
            this.vendasPToolStripMenuItem.Text = "Vendas por Cliente";
            this.vendasPToolStripMenuItem.Click += new System.EventHandler(this.vendasPToolStripMenuItem_Click);
            // 
            // relatorioFinanceiroToolStripMenuItem
            // 
            this.relatorioFinanceiroToolStripMenuItem.Name = "relatorioFinanceiroToolStripMenuItem";
            this.relatorioFinanceiroToolStripMenuItem.Size = new System.Drawing.Size(223, 26);
            this.relatorioFinanceiroToolStripMenuItem.Text = "Financeiro";
            this.relatorioFinanceiroToolStripMenuItem.Click += new System.EventHandler(this.relatorioFinanceiroToolStripMenuItem_Click_1);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.criarReceitaToolStripMenuItem});
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(85, 25);
            this.toolStripMenuItem1.Text = "Receitas";
            // 
            // criarReceitaToolStripMenuItem
            // 
            this.criarReceitaToolStripMenuItem.Name = "criarReceitaToolStripMenuItem";
            this.criarReceitaToolStripMenuItem.Size = new System.Drawing.Size(176, 26);
            this.criarReceitaToolStripMenuItem.Text = "Criar Receita";
            this.criarReceitaToolStripMenuItem.Click += new System.EventHandler(this.criarReceitaToolStripMenuItem_Click);
            // 
            // lblUsuario
            // 
            this.lblUsuario.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUsuario.Location = new System.Drawing.Point(270, 40);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(600, 23);
            this.lblUsuario.TabIndex = 0;
            // 
            // panelSide
            // 
            this.panelSide.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelSide.Controls.Add(this.cardCaixa);
            this.panelSide.Controls.Add(this.cardEntradas);
            this.panelSide.Controls.Add(this.cardSaidas);
            this.panelSide.Controls.Add(this.cardVendas);
            this.panelSide.Controls.Add(this.cardSaldo);
            this.panelSide.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSide.Location = new System.Drawing.Point(0, 29);
            this.panelSide.Name = "panelSide";
            this.panelSide.Size = new System.Drawing.Size(260, 671);
            this.panelSide.TabIndex = 1;
            // 
            // cardCaixa
            // 
            this.cardCaixa.Location = new System.Drawing.Point(3, 106);
            this.cardCaixa.Name = "cardCaixa";
            this.cardCaixa.Size = new System.Drawing.Size(200, 100);
            this.cardCaixa.TabIndex = 0;
            // 
            // cardEntradas
            // 
            this.cardEntradas.Location = new System.Drawing.Point(3, 221);
            this.cardEntradas.Name = "cardEntradas";
            this.cardEntradas.Size = new System.Drawing.Size(200, 100);
            this.cardEntradas.TabIndex = 1;
            // 
            // cardSaidas
            // 
            this.cardSaidas.Location = new System.Drawing.Point(3, 327);
            this.cardSaidas.Name = "cardSaidas";
            this.cardSaidas.Size = new System.Drawing.Size(200, 100);
            this.cardSaidas.TabIndex = 2;
            // 
            // cardVendas
            // 
            this.cardVendas.Location = new System.Drawing.Point(3, 433);
            this.cardVendas.Name = "cardVendas";
            this.cardVendas.Size = new System.Drawing.Size(200, 100);
            this.cardVendas.TabIndex = 3;
            // 
            // cardSaldo
            // 
            this.cardSaldo.Location = new System.Drawing.Point(3, 3);
            this.cardSaldo.Name = "cardSaldo";
            this.cardSaldo.Size = new System.Drawing.Size(200, 100);
            this.cardSaldo.TabIndex = 4;
            // 
            // lblCardCaixaTitle
            // 
            this.lblCardCaixaTitle.Location = new System.Drawing.Point(0, 0);
            this.lblCardCaixaTitle.Name = "lblCardCaixaTitle";
            this.lblCardCaixaTitle.Size = new System.Drawing.Size(100, 23);
            this.lblCardCaixaTitle.TabIndex = 0;
            // 
            // lblCardCaixaValue
            // 
            this.lblCardCaixaValue.Location = new System.Drawing.Point(0, 0);
            this.lblCardCaixaValue.Name = "lblCardCaixaValue";
            this.lblCardCaixaValue.Size = new System.Drawing.Size(100, 23);
            this.lblCardCaixaValue.TabIndex = 0;
            // 
            // lblCardEntradasTitle
            // 
            this.lblCardEntradasTitle.Location = new System.Drawing.Point(0, 0);
            this.lblCardEntradasTitle.Name = "lblCardEntradasTitle";
            this.lblCardEntradasTitle.Size = new System.Drawing.Size(100, 23);
            this.lblCardEntradasTitle.TabIndex = 0;
            // 
            // lblCardEntradasValue
            // 
            this.lblCardEntradasValue.Location = new System.Drawing.Point(0, 0);
            this.lblCardEntradasValue.Name = "lblCardEntradasValue";
            this.lblCardEntradasValue.Size = new System.Drawing.Size(100, 23);
            this.lblCardEntradasValue.TabIndex = 0;
            // 
            // lblCardSaidasTitle
            // 
            this.lblCardSaidasTitle.Location = new System.Drawing.Point(0, 0);
            this.lblCardSaidasTitle.Name = "lblCardSaidasTitle";
            this.lblCardSaidasTitle.Size = new System.Drawing.Size(100, 23);
            this.lblCardSaidasTitle.TabIndex = 0;
            // 
            // lblCardSaidasValue
            // 
            this.lblCardSaidasValue.Location = new System.Drawing.Point(0, 0);
            this.lblCardSaidasValue.Name = "lblCardSaidasValue";
            this.lblCardSaidasValue.Size = new System.Drawing.Size(100, 23);
            this.lblCardSaidasValue.TabIndex = 0;
            // 
            // lblCardVendasTitle
            // 
            this.lblCardVendasTitle.Location = new System.Drawing.Point(0, 0);
            this.lblCardVendasTitle.Name = "lblCardVendasTitle";
            this.lblCardVendasTitle.Size = new System.Drawing.Size(100, 23);
            this.lblCardVendasTitle.TabIndex = 0;
            // 
            // lblCardVendasValue
            // 
            this.lblCardVendasValue.Location = new System.Drawing.Point(0, 0);
            this.lblCardVendasValue.Name = "lblCardVendasValue";
            this.lblCardVendasValue.Size = new System.Drawing.Size(100, 23);
            this.lblCardVendasValue.TabIndex = 0;
            // 
            // lblCardSaldoTitle
            // 
            this.lblCardSaldoTitle.Location = new System.Drawing.Point(0, 0);
            this.lblCardSaldoTitle.Name = "lblCardSaldoTitle";
            this.lblCardSaldoTitle.Size = new System.Drawing.Size(100, 23);
            this.lblCardSaldoTitle.TabIndex = 0;
            // 
            // lblCardSaldoValue
            // 
            this.lblCardSaldoValue.Location = new System.Drawing.Point(0, 0);
            this.lblCardSaldoValue.Name = "lblCardSaldoValue";
            this.lblCardSaldoValue.Size = new System.Drawing.Size(100, 23);
            this.lblCardSaldoValue.TabIndex = 0;
            // 
            // FecharCaixaToolStripMenuItem2
            // 
            this.FecharCaixaToolStripMenuItem2.Name = "FecharCaixaToolStripMenuItem2";
            this.FecharCaixaToolStripMenuItem2.Size = new System.Drawing.Size(225, 26);
            this.FecharCaixaToolStripMenuItem2.Text = "Fechar Caixa";
            this.FecharCaixaToolStripMenuItem2.Click += new System.EventHandler(this.FecharCaixaToolStripMenuItem2_Click);
            // 
            // FrmPrincipal
            // 
            this.ClientSize = new System.Drawing.Size(1300, 700);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.panelSide);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FrmPrincipal";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmPrincipal_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panelSide.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

       

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem cadastrosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem produtosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clientesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem usuáriosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem vendasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem vendasToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem caixaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem abrirCaixaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem movimentaçõesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem hitoricoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem relatóriosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem vendasToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem vendasPToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem relatorioFinanceiroToolStripMenuItem;
        private System.Windows.Forms.Label lblUsuario;

        private System.Windows.Forms.Panel panelSide;

        private System.Windows.Forms.Panel cardCaixa;
        private System.Windows.Forms.Label lblCardCaixaTitle;
        public System.Windows.Forms.Label lblCardCaixaValue;

        private System.Windows.Forms.Panel cardEntradas;
        private System.Windows.Forms.Label lblCardEntradasTitle;
        public System.Windows.Forms.Label lblCardEntradasValue;

        private System.Windows.Forms.Panel cardSaidas;
        private System.Windows.Forms.Label lblCardSaidasTitle;
        public System.Windows.Forms.Label lblCardSaidasValue;

        private System.Windows.Forms.Panel cardVendas;
        private System.Windows.Forms.Label lblCardVendasTitle;
        public System.Windows.Forms.Label lblCardVendasValue;

        private System.Windows.Forms.Panel cardSaldo;
        private System.Windows.Forms.Label lblCardSaldoTitle;
        public System.Windows.Forms.Label lblCardSaldoValue;
        private ToolStripMenuItem fornecedoresToolStripMenuItem;
        private ToolStripMenuItem insumosToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem criarReceitaToolStripMenuItem;
        private ToolStripMenuItem FecharCaixaToolStripMenuItem2;
    }
}
