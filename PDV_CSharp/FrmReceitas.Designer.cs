namespace PDV_CSharp
{
    partial class FrmReceitas
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dgvReceitas = new System.Windows.Forms.DataGridView();
            this.txtPesquisar = new System.Windows.Forms.TextBox();
            this.btnPesquisarReceita = new System.Windows.Forms.Button();

            this.groupBoxDados = new System.Windows.Forms.GroupBox();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.labelNome = new System.Windows.Forms.Label();
            this.txtCategoria = new System.Windows.Forms.TextBox();
            this.labelCategoria = new System.Windows.Forms.Label();
            this.txtRendimento = new System.Windows.Forms.TextBox();
            this.labelRendimento = new System.Windows.Forms.Label();

            this.groupBoxItens = new System.Windows.Forms.GroupBox();
            this.dgvItens = new System.Windows.Forms.DataGridView();
            this.btnAdicionarItem = new System.Windows.Forms.Button();
            this.btnEditarItem = new System.Windows.Forms.Button();
            this.btnRemoverItem = new System.Windows.Forms.Button();

            this.labelCustoTotal = new System.Windows.Forms.Label();
            this.txtCustoTotal = new System.Windows.Forms.TextBox();
            this.labelMargem = new System.Windows.Forms.Label();
            this.txtMargem = new System.Windows.Forms.TextBox();
            this.labelPrecoSugerido = new System.Windows.Forms.Label();
            this.txtPrecoSugerido = new System.Windows.Forms.TextBox();

            this.btnNovo = new System.Windows.Forms.Button();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.btnFechar = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvReceitas)).BeginInit();
            this.groupBoxDados.SuspendLayout();
            this.groupBoxItens.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItens)).BeginInit();
            this.SuspendLayout();

            // dgvReceitas
            this.dgvReceitas.AllowUserToAddRows = false;
            this.dgvReceitas.AllowUserToDeleteRows = false;
            this.dgvReceitas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReceitas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReceitas.Location = new System.Drawing.Point(12, 44);
            this.dgvReceitas.MultiSelect = false;
            this.dgvReceitas.Name = "dgvReceitas";
            this.dgvReceitas.ReadOnly = true;
            this.dgvReceitas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReceitas.Size = new System.Drawing.Size(360, 520);
            this.dgvReceitas.TabIndex = 0;
            this.dgvReceitas.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReceitas_CellDoubleClick);

            // txtPesquisar
            this.txtPesquisar.Location = new System.Drawing.Point(12, 12);
            this.txtPesquisar.Name = "txtPesquisar";
            this.txtPesquisar.Size = new System.Drawing.Size(280, 20);
            this.txtPesquisar.TabIndex = 1;

            // btnPesquisarReceita
            this.btnPesquisarReceita.Location = new System.Drawing.Point(298, 10);
            this.btnPesquisarReceita.Name = "btnPesquisarReceita";
            this.btnPesquisarReceita.Size = new System.Drawing.Size(74, 23);
            this.btnPesquisarReceita.TabIndex = 2;
            this.btnPesquisarReceita.Text = "Pesquisar";
            this.btnPesquisarReceita.UseVisualStyleBackColor = true;
            this.btnPesquisarReceita.Click += new System.EventHandler(this.btnPesquisarReceita_Click);

            // groupBoxDados
            this.groupBoxDados.Controls.Add(this.txtNome);
            this.groupBoxDados.Controls.Add(this.labelNome);
            this.groupBoxDados.Controls.Add(this.txtCategoria);
            this.groupBoxDados.Controls.Add(this.labelCategoria);
            this.groupBoxDados.Controls.Add(this.txtRendimento);
            this.groupBoxDados.Controls.Add(this.labelRendimento);
            this.groupBoxDados.Location = new System.Drawing.Point(390, 12);
            this.groupBoxDados.Name = "groupBoxDados";
            this.groupBoxDados.Size = new System.Drawing.Size(700, 110);
            this.groupBoxDados.TabIndex = 3;
            this.groupBoxDados.TabStop = false;
            this.groupBoxDados.Text = "Dados da Receita";

            // txtNome / labelNome
            this.labelNome.AutoSize = true;
            this.labelNome.Location = new System.Drawing.Point(12, 25);
            this.labelNome.Name = "labelNome";
            this.labelNome.Size = new System.Drawing.Size(38, 13);
            this.labelNome.Text = "Nome:";
            this.txtNome.Location = new System.Drawing.Point(80, 22);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(600, 20);

            // txtCategoria / labelCategoria
            this.labelCategoria.AutoSize = true;
            this.labelCategoria.Location = new System.Drawing.Point(12, 55);
            this.labelCategoria.Name = "labelCategoria";
            this.labelCategoria.Size = new System.Drawing.Size(61, 13);
            this.labelCategoria.Text = "Categoria:";
            this.txtCategoria.Location = new System.Drawing.Point(80, 52);
            this.txtCategoria.Name = "txtCategoria";
            this.txtCategoria.Size = new System.Drawing.Size(200, 20);

            // txtRendimento / labelRendimento
            this.labelRendimento.AutoSize = true;
            this.labelRendimento.Location = new System.Drawing.Point(300, 55);
            this.labelRendimento.Name = "labelRendimento";
            this.labelRendimento.Size = new System.Drawing.Size(67, 13);
            this.labelRendimento.Text = "Rendimento:";
            this.txtRendimento.Location = new System.Drawing.Point(370, 52);
            this.txtRendimento.Name = "txtRendimento";
            this.txtRendimento.Size = new System.Drawing.Size(150, 20);

            // groupBoxItens
            this.groupBoxItens.Controls.Add(this.dgvItens);
            this.groupBoxItens.Controls.Add(this.btnAdicionarItem);
            this.groupBoxItens.Controls.Add(this.btnEditarItem);
            this.groupBoxItens.Controls.Add(this.btnRemoverItem);
            this.groupBoxItens.Location = new System.Drawing.Point(390, 130);
            this.groupBoxItens.Name = "groupBoxItens";
            this.groupBoxItens.Size = new System.Drawing.Size(700, 300);
            this.groupBoxItens.TabIndex = 4;
            this.groupBoxItens.TabStop = false;
            this.groupBoxItens.Text = "Itens da Receita";

            // dgvItens
            this.dgvItens.AllowUserToAddRows = false;
            this.dgvItens.AllowUserToDeleteRows = false;
            this.dgvItens.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItens.Location = new System.Drawing.Point(15, 22);
            this.dgvItens.MultiSelect = false;
            this.dgvItens.Name = "dgvItens";
            this.dgvItens.ReadOnly = true;
            this.dgvItens.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItens.Size = new System.Drawing.Size(670, 230);
            this.dgvItens.TabIndex = 0;

            // Buttons for items
            this.btnAdicionarItem.Location = new System.Drawing.Point(15, 260);
            this.btnAdicionarItem.Name = "btnAdicionarItem";
            this.btnAdicionarItem.Size = new System.Drawing.Size(120, 28);
            this.btnAdicionarItem.TabIndex = 1;
            this.btnAdicionarItem.Text = "Adicionar Item";
            this.btnAdicionarItem.UseVisualStyleBackColor = true;
            this.btnAdicionarItem.Click += new System.EventHandler(this.btnAdicionarItem_Click);

            this.btnEditarItem.Location = new System.Drawing.Point(150, 260);
            this.btnEditarItem.Name = "btnEditarItem";
            this.btnEditarItem.Size = new System.Drawing.Size(120, 28);
            this.btnEditarItem.TabIndex = 2;
            this.btnEditarItem.Text = "Editar Item";
            this.btnEditarItem.UseVisualStyleBackColor = true;
            this.btnEditarItem.Click += new System.EventHandler(this.btnEditarItem_Click);

            this.btnRemoverItem.Location = new System.Drawing.Point(285, 260);
            this.btnRemoverItem.Name = "btnRemoverItem";
            this.btnRemoverItem.Size = new System.Drawing.Size(120, 28);
            this.btnRemoverItem.TabIndex = 3;
            this.btnRemoverItem.Text = "Remover Item";
            this.btnRemoverItem.UseVisualStyleBackColor = true;
            this.btnRemoverItem.Click += new System.EventHandler(this.btnRemoverItem_Click);

            // Totals and pricing controls
            this.labelCustoTotal.AutoSize = true;
            this.labelCustoTotal.Location = new System.Drawing.Point(390, 440);
            this.labelCustoTotal.Text = "Custo Total:";

            this.txtCustoTotal.Location = new System.Drawing.Point(470, 436);
            this.txtCustoTotal.Name = "txtCustoTotal";
            this.txtCustoTotal.ReadOnly = true;
            this.txtCustoTotal.Size = new System.Drawing.Size(120, 20);
            this.txtCustoTotal.Text = "R$ 0,00";

            this.labelMargem.AutoSize = true;
            this.labelMargem.Location = new System.Drawing.Point(600, 440);
            this.labelMargem.Text = "Margem %:";

            this.txtMargem.Location = new System.Drawing.Point(670, 436);
            this.txtMargem.Name = "txtMargem";
            this.txtMargem.Size = new System.Drawing.Size(60, 20);
            this.txtMargem.Text = "20";
            this.txtMargem.Leave += new System.EventHandler(this.txtMargem_Leave);

            this.labelPrecoSugerido.AutoSize = true;
            this.labelPrecoSugerido.Location = new System.Drawing.Point(740, 440);
            this.labelPrecoSugerido.Text = "Preço Sugerido:";

            this.txtPrecoSugerido.Location = new System.Drawing.Point(840, 436);
            this.txtPrecoSugerido.Name = "txtPrecoSugerido";
            this.txtPrecoSugerido.ReadOnly = true;
            this.txtPrecoSugerido.Size = new System.Drawing.Size(120, 20);
            this.txtPrecoSugerido.Text = "R$ 0,00";

            // Bottom Buttons
            this.btnNovo.Location = new System.Drawing.Point(390, 480);
            this.btnNovo.Name = "btnNovo";
            this.btnNovo.Size = new System.Drawing.Size(90, 28);
            this.btnNovo.Text = "Novo";
            this.btnNovo.UseVisualStyleBackColor = true;
            this.btnNovo.Click += new System.EventHandler(this.btnNovo_Click);

            this.btnSalvar.Location = new System.Drawing.Point(500, 480);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(120, 28);
            this.btnSalvar.Text = "Salvar Receita";
            this.btnSalvar.UseVisualStyleBackColor = true;
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);

            this.btnFechar.Location = new System.Drawing.Point(640, 480);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Size = new System.Drawing.Size(90, 28);
            this.btnFechar.Text = "Fechar";
            this.btnFechar.UseVisualStyleBackColor = true;
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);

            // FrmReceitas
            this.ClientSize = new System.Drawing.Size(1100, 580);
            this.Controls.Add(this.btnFechar);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.btnNovo);
            this.Controls.Add(this.txtPrecoSugerido);
            this.Controls.Add(this.labelPrecoSugerido);
            this.Controls.Add(this.txtMargem);
            this.Controls.Add(this.labelMargem);
            this.Controls.Add(this.txtCustoTotal);
            this.Controls.Add(this.labelCustoTotal);
            this.Controls.Add(this.groupBoxItens);
            this.Controls.Add(this.groupBoxDados);
            this.Controls.Add(this.btnPesquisarReceita);
            this.Controls.Add(this.txtPesquisar);
            this.Controls.Add(this.dgvReceitas);
            this.Name = "FrmReceitas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Receitas";
            this.Load += new System.EventHandler(this.FrmReceitas_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvReceitas)).EndInit();
            this.groupBoxDados.ResumeLayout(false);
            this.groupBoxDados.PerformLayout();
            this.groupBoxItens.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvItens)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvReceitas;
        private System.Windows.Forms.TextBox txtPesquisar;
        private System.Windows.Forms.Button btnPesquisarReceita;

        private System.Windows.Forms.GroupBox groupBoxDados;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label labelNome;
        private System.Windows.Forms.TextBox txtCategoria;
        private System.Windows.Forms.Label labelCategoria;
        private System.Windows.Forms.TextBox txtRendimento;
        private System.Windows.Forms.Label labelRendimento;

        private System.Windows.Forms.GroupBox groupBoxItens;
        private System.Windows.Forms.DataGridView dgvItens;
        private System.Windows.Forms.Button btnAdicionarItem;
        private System.Windows.Forms.Button btnEditarItem;
        private System.Windows.Forms.Button btnRemoverItem;

        private System.Windows.Forms.Label labelCustoTotal;
        private System.Windows.Forms.TextBox txtCustoTotal;
        private System.Windows.Forms.Label labelMargem;
        private System.Windows.Forms.TextBox txtMargem;
        private System.Windows.Forms.Label labelPrecoSugerido;
        private System.Windows.Forms.TextBox txtPrecoSugerido;

        private System.Windows.Forms.Button btnNovo;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.Button btnFechar;
    }
}
