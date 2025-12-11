namespace PDV_CSharp
{
    partial class FrmRelatorioFinanceiro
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
            this.panelFiltros = new System.Windows.Forms.Panel();
            this.btnGerar = new System.Windows.Forms.Button();
            this.groupPeriodo = new System.Windows.Forms.GroupBox();
            this.dtFim = new System.Windows.Forms.DateTimePicker();
            this.dtInicio = new System.Windows.Forms.DateTimePicker();
            this.lblFim = new System.Windows.Forms.Label();
            this.lblInicio = new System.Windows.Forms.Label();
            this.groupMov = new System.Windows.Forms.GroupBox();
            this.chkSaidas = new System.Windows.Forms.CheckBox();
            this.chkEntradas = new System.Windows.Forms.CheckBox();
            this.dgvRelatorio = new System.Windows.Forms.DataGridView();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblTotalEntradas = new System.Windows.Forms.Label();
            this.lblTotalSaidas = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblSaldoFinal = new System.Windows.Forms.Label();
            this.panelFiltros.SuspendLayout();
            this.groupPeriodo.SuspendLayout();
            this.groupMov.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRelatorio)).BeginInit();
            this.SuspendLayout();
            // 
            // panelFiltros
            // 
            this.panelFiltros.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelFiltros.Controls.Add(this.btnGerar);
            this.panelFiltros.Controls.Add(this.groupPeriodo);
            this.panelFiltros.Controls.Add(this.groupMov);
            this.panelFiltros.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelFiltros.Location = new System.Drawing.Point(0, 0);
            this.panelFiltros.Name = "panelFiltros";
            this.panelFiltros.Size = new System.Drawing.Size(214, 468);
            this.panelFiltros.TabIndex = 0;
            // 
            // btnGerar
            // 
            this.btnGerar.BackColor = System.Drawing.Color.SteelBlue;
            this.btnGerar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGerar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGerar.ForeColor = System.Drawing.Color.White;
            this.btnGerar.Location = new System.Drawing.Point(21, 364);
            this.btnGerar.Name = "btnGerar";
            this.btnGerar.Size = new System.Drawing.Size(171, 35);
            this.btnGerar.TabIndex = 3;
            this.btnGerar.Text = "GERAR RELATÓRIO";
            this.btnGerar.UseVisualStyleBackColor = false;
            this.btnGerar.Click += new System.EventHandler(this.btnGerar_Click);
            // 
            // groupPeriodo
            // 
            this.groupPeriodo.Controls.Add(this.dtFim);
            this.groupPeriodo.Controls.Add(this.dtInicio);
            this.groupPeriodo.Controls.Add(this.lblFim);
            this.groupPeriodo.Controls.Add(this.lblInicio);
            this.groupPeriodo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupPeriodo.Location = new System.Drawing.Point(13, 130);
            this.groupPeriodo.Name = "groupPeriodo";
            this.groupPeriodo.Size = new System.Drawing.Size(189, 130);
            this.groupPeriodo.TabIndex = 2;
            this.groupPeriodo.TabStop = false;
            this.groupPeriodo.Text = "Período";
            // 
            // dtFim
            // 
            this.dtFim.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFim.Location = new System.Drawing.Point(13, 91);
            this.dtFim.Name = "dtFim";
            this.dtFim.Size = new System.Drawing.Size(155, 23);
            this.dtFim.TabIndex = 3;
            // 
            // dtInicio
            // 
            this.dtInicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtInicio.Location = new System.Drawing.Point(13, 43);
            this.dtInicio.Name = "dtInicio";
            this.dtInicio.Size = new System.Drawing.Size(155, 23);
            this.dtInicio.TabIndex = 1;
            // 
            // lblFim
            // 
            this.lblFim.AutoSize = true;
            this.lblFim.Location = new System.Drawing.Point(13, 74);
            this.lblFim.Name = "lblFim";
            this.lblFim.Size = new System.Drawing.Size(30, 15);
            this.lblFim.TabIndex = 2;
            this.lblFim.Text = "Fim:";
            // 
            // lblInicio
            // 
            this.lblInicio.AutoSize = true;
            this.lblInicio.Location = new System.Drawing.Point(13, 26);
            this.lblInicio.Name = "lblInicio";
            this.lblInicio.Size = new System.Drawing.Size(40, 15);
            this.lblInicio.TabIndex = 0;
            this.lblInicio.Text = "Início:";
            // 
            // groupMov
            // 
            this.groupMov.Controls.Add(this.chkSaidas);
            this.groupMov.Controls.Add(this.chkEntradas);
            this.groupMov.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupMov.Location = new System.Drawing.Point(13, 17);
            this.groupMov.Name = "groupMov";
            this.groupMov.Size = new System.Drawing.Size(189, 95);
            this.groupMov.TabIndex = 1;
            this.groupMov.TabStop = false;
            this.groupMov.Text = "Tipo de Movimentação";
            // 
            // chkSaidas
            // 
            this.chkSaidas.AutoSize = true;
            this.chkSaidas.Location = new System.Drawing.Point(17, 61);
            this.chkSaidas.Name = "chkSaidas";
            this.chkSaidas.Size = new System.Drawing.Size(60, 19);
            this.chkSaidas.TabIndex = 1;
            this.chkSaidas.Text = "Saídas";
            this.chkSaidas.UseVisualStyleBackColor = true;
            // 
            // chkEntradas
            // 
            this.chkEntradas.AutoSize = true;
            this.chkEntradas.Checked = true;
            this.chkEntradas.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkEntradas.Location = new System.Drawing.Point(17, 30);
            this.chkEntradas.Name = "chkEntradas";
            this.chkEntradas.Size = new System.Drawing.Size(73, 19);
            this.chkEntradas.TabIndex = 0;
            this.chkEntradas.Text = "Entradas";
            this.chkEntradas.UseVisualStyleBackColor = true;
            // 
            // dgvRelatorio
            // 
            this.dgvRelatorio.AllowUserToAddRows = false;
            this.dgvRelatorio.AllowUserToDeleteRows = false;
            this.dgvRelatorio.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRelatorio.BackgroundColor = System.Drawing.Color.White;
            this.dgvRelatorio.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRelatorio.Location = new System.Drawing.Point(223, 52);
            this.dgvRelatorio.Name = "dgvRelatorio";
            this.dgvRelatorio.ReadOnly = true;
            this.dgvRelatorio.Size = new System.Drawing.Size(686, 292);
            this.dgvRelatorio.TabIndex = 4;
            // 
            // lblTitulo
            // 
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(223, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(686, 35);
            this.lblTitulo.TabIndex = 5;
            this.lblTitulo.Text = "Relatório Financeiro";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotalEntradas
            // 
            this.lblTotalEntradas.AutoSize = true;
            this.lblTotalEntradas.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalEntradas.Location = new System.Drawing.Point(663, 364);
            this.lblTotalEntradas.Name = "lblTotalEntradas";
            this.lblTotalEntradas.Size = new System.Drawing.Size(29, 21);
            this.lblTotalEntradas.TabIndex = 6;
            this.lblTotalEntradas.Text = "R$";
            // 
            // lblTotalSaidas
            // 
            this.lblTotalSaidas.AutoSize = true;
            this.lblTotalSaidas.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalSaidas.Location = new System.Drawing.Point(663, 385);
            this.lblTotalSaidas.Name = "lblTotalSaidas";
            this.lblTotalSaidas.Size = new System.Drawing.Size(29, 21);
            this.lblTotalSaidas.TabIndex = 7;
            this.lblTotalSaidas.Text = "R$";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(512, 364);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(145, 21);
            this.label1.TabIndex = 9;
            this.label1.Text = "Total de Entradas:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(529, 385);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(128, 21);
            this.label2.TabIndex = 10;
            this.label2.Text = "Total de Saidas:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Green;
            this.label3.Location = new System.Drawing.Point(559, 408);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 21);
            this.label3.TabIndex = 11;
            this.label3.Text = "Saldo Final:";
            // 
            // lblSaldoFinal
            // 
            this.lblSaldoFinal.AutoSize = true;
            this.lblSaldoFinal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSaldoFinal.ForeColor = System.Drawing.Color.Green;
            this.lblSaldoFinal.Location = new System.Drawing.Point(663, 408);
            this.lblSaldoFinal.Name = "lblSaldoFinal";
            this.lblSaldoFinal.Size = new System.Drawing.Size(29, 21);
            this.lblSaldoFinal.TabIndex = 8;
            this.lblSaldoFinal.Text = "R$";
            // 
            // FrmRelatorioFinanceiro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(926, 468);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblSaldoFinal);
            this.Controls.Add(this.lblTotalSaidas);
            this.Controls.Add(this.lblTotalEntradas);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.dgvRelatorio);
            this.Controls.Add(this.panelFiltros);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FrmRelatorioFinanceiro";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Relatório Financeiro";
            this.panelFiltros.ResumeLayout(false);
            this.groupPeriodo.ResumeLayout(false);
            this.groupPeriodo.PerformLayout();
            this.groupMov.ResumeLayout(false);
            this.groupMov.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRelatorio)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelFiltros;
        private System.Windows.Forms.GroupBox groupPeriodo;
        private System.Windows.Forms.Label lblFim;
        private System.Windows.Forms.Label lblInicio;
        private System.Windows.Forms.DateTimePicker dtFim;
        private System.Windows.Forms.DateTimePicker dtInicio;
        private System.Windows.Forms.GroupBox groupMov;
        private System.Windows.Forms.CheckBox chkSaidas;
        private System.Windows.Forms.CheckBox chkEntradas;
        private System.Windows.Forms.Button btnGerar;
        private System.Windows.Forms.DataGridView dgvRelatorio;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblTotalEntradas;
        private System.Windows.Forms.Label lblTotalSaidas;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblSaldoFinal;
    }
}
