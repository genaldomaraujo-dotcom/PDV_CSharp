namespace PDV_CSharp
{
    partial class FrmQuantidade
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblQtd = new System.Windows.Forms.Label();
            this.txtQuantidade = new System.Windows.Forms.TextBox();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.lblUnidadeOriginal = new System.Windows.Forms.Label();
            this.txtUnidadeOriginal = new System.Windows.Forms.TextBox();
            this.lblUnidadeReceita = new System.Windows.Forms.Label();
            this.cmbUnidadeReceita = new System.Windows.Forms.ComboBox();
            this.lblConversao = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(12, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(396, 32);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Quantidade do Insumo";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblQtd
            // 
            this.lblQtd.AutoSize = true;
            this.lblQtd.Location = new System.Drawing.Point(24, 70);
            this.lblQtd.Name = "lblQtd";
            this.lblQtd.Size = new System.Drawing.Size(124, 19);
            this.lblQtd.TabIndex = 1;
            this.lblQtd.Text = "Quantidade usada:";
            // 
            // txtQuantidade
            // 
            this.txtQuantidade.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtQuantidade.Location = new System.Drawing.Point(28, 92);
            this.txtQuantidade.Name = "txtQuantidade";
            this.txtQuantidade.Size = new System.Drawing.Size(150, 25);
            this.txtQuantidade.TabIndex = 0;
            this.txtQuantidade.TextChanged += new System.EventHandler(this.txtQuantidade_TextChanged);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnOK.Location = new System.Drawing.Point(84, 285);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(100, 32);
            this.btnOK.TabIndex = 3;
            this.btnOK.Text = "Confirmar";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCancelar.Location = new System.Drawing.Point(210, 285);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(100, 32);
            this.btnCancelar.TabIndex = 4;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // lblUnidadeOriginal
            // 
            this.lblUnidadeOriginal.AutoSize = true;
            this.lblUnidadeOriginal.Location = new System.Drawing.Point(24, 140);
            this.lblUnidadeOriginal.Name = "lblUnidadeOriginal";
            this.lblUnidadeOriginal.Size = new System.Drawing.Size(112, 19);
            this.lblUnidadeOriginal.TabIndex = 3;
            this.lblUnidadeOriginal.Text = "Unidade original:";
            // 
            // txtUnidadeOriginal
            // 
            this.txtUnidadeOriginal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUnidadeOriginal.Location = new System.Drawing.Point(28, 162);
            this.txtUnidadeOriginal.Name = "txtUnidadeOriginal";
            this.txtUnidadeOriginal.ReadOnly = true;
            this.txtUnidadeOriginal.Size = new System.Drawing.Size(150, 25);
            this.txtUnidadeOriginal.TabIndex = 10;
            this.txtUnidadeOriginal.TabStop = false;
            // 
            // lblUnidadeReceita
            // 
            this.lblUnidadeReceita.AutoSize = true;
            this.lblUnidadeReceita.Location = new System.Drawing.Point(200, 70);
            this.lblUnidadeReceita.Name = "lblUnidadeReceita";
            this.lblUnidadeReceita.Size = new System.Drawing.Size(166, 19);
            this.lblUnidadeReceita.TabIndex = 2;
            this.lblUnidadeReceita.Text = "Unidade usada na receita:";
            // 
            // cmbUnidadeReceita
            // 
            this.cmbUnidadeReceita.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUnidadeReceita.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbUnidadeReceita.FormattingEnabled = true;
            this.cmbUnidadeReceita.Location = new System.Drawing.Point(204, 92);
            this.cmbUnidadeReceita.Name = "cmbUnidadeReceita";
            this.cmbUnidadeReceita.Size = new System.Drawing.Size(150, 25);
            this.cmbUnidadeReceita.TabIndex = 1;
            this.cmbUnidadeReceita.SelectedIndexChanged += new System.EventHandler(this.cmbUnidadeReceita_SelectedIndexChanged);
            // 
            // lblConversao
            // 
            this.lblConversao.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.lblConversao.Location = new System.Drawing.Point(24, 210);
            this.lblConversao.Name = "lblConversao";
            this.lblConversao.Size = new System.Drawing.Size(350, 23);
            this.lblConversao.TabIndex = 4;
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSubtotal.Location = new System.Drawing.Point(24, 240);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(350, 23);
            this.lblSubtotal.TabIndex = 5;
            this.lblSubtotal.Text = "Subtotal: R$ 0,00";
            // 
            // FrmQuantidade
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(420, 340);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.lblSubtotal);
            this.Controls.Add(this.lblConversao);
            this.Controls.Add(this.txtUnidadeOriginal);
            this.Controls.Add(this.lblUnidadeOriginal);
            this.Controls.Add(this.cmbUnidadeReceita);
            this.Controls.Add(this.lblUnidadeReceita);
            this.Controls.Add(this.txtQuantidade);
            this.Controls.Add(this.lblQtd);
            this.Controls.Add(this.lblTitulo);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmQuantidade";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quantidade do Insumo";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblQtd;
        private System.Windows.Forms.TextBox txtQuantidade;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Label lblUnidadeOriginal;
        private System.Windows.Forms.TextBox txtUnidadeOriginal;
        private System.Windows.Forms.Label lblUnidadeReceita;
        private System.Windows.Forms.ComboBox cmbUnidadeReceita;
        private System.Windows.Forms.Label lblConversao;
        private System.Windows.Forms.Label lblSubtotal;
    }
}
