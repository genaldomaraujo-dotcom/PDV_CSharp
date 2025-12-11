namespace PDV_CSharp
{
    partial class FrmInsumos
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
            this.dgvInsumos = new System.Windows.Forms.DataGridView();
            this.txtPesquisar = new System.Windows.Forms.TextBox();
            this.btnPesquisar = new System.Windows.Forms.Button();

            this.groupBoxDados = new System.Windows.Forms.GroupBox();
            this.labelNome = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();

            this.labelUnidade = new System.Windows.Forms.Label();
            this.cmbUnidade = new System.Windows.Forms.ComboBox();

            this.labelCusto = new System.Windows.Forms.Label();
            this.txtCusto = new System.Windows.Forms.TextBox();

            this.labelEstoque = new System.Windows.Forms.Label();
            this.txtEstoque = new System.Windows.Forms.TextBox();

            this.labelEstMin = new System.Windows.Forms.Label();
            this.txtEstMin = new System.Windows.Forms.TextBox();

            this.labelFornecedor = new System.Windows.Forms.Label();
            this.txtFornecedor = new System.Windows.Forms.TextBox();
            this.btnPesquisarFornecedor = new System.Windows.Forms.Button();

            this.labelObs = new System.Windows.Forms.Label();
            this.txtObservacoes = new System.Windows.Forms.TextBox();

            this.btnNovo = new System.Windows.Forms.Button();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnExcluir = new System.Windows.Forms.Button();
            this.btnFechar = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvInsumos)).BeginInit();
            this.groupBoxDados.SuspendLayout();
            this.SuspendLayout();

            // dgvInsumos
            this.dgvInsumos.AllowUserToAddRows = false;
            this.dgvInsumos.AllowUserToDeleteRows = false;
            this.dgvInsumos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInsumos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInsumos.Location = new System.Drawing.Point(12, 42);
            this.dgvInsumos.MultiSelect = false;
            this.dgvInsumos.Name = "dgvInsumos";
            this.dgvInsumos.ReadOnly = true;
            this.dgvInsumos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInsumos.Size = new System.Drawing.Size(880, 240);
            this.dgvInsumos.TabIndex = 0;
            this.dgvInsumos.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvInsumos_CellDoubleClick);

            // txtPesquisar
            this.txtPesquisar.Location = new System.Drawing.Point(12, 12);
            this.txtPesquisar.Name = "txtPesquisar";
            this.txtPesquisar.Size = new System.Drawing.Size(720, 20);
            this.txtPesquisar.TabIndex = 1;

            // btnPesquisar
            this.btnPesquisar.Location = new System.Drawing.Point(740, 10);
            this.btnPesquisar.Name = "btnPesquisar";
            this.btnPesquisar.Size = new System.Drawing.Size(75, 23);
            this.btnPesquisar.TabIndex = 2;
            this.btnPesquisar.Text = "Pesquisar";
            this.btnPesquisar.UseVisualStyleBackColor = true;
            this.btnPesquisar.Click += new System.EventHandler(this.btnPesquisar_Click);

            // groupBoxDados
            this.groupBoxDados.Controls.Add(this.labelNome);
            this.groupBoxDados.Controls.Add(this.txtNome);

            this.groupBoxDados.Controls.Add(this.labelUnidade);
            this.groupBoxDados.Controls.Add(this.cmbUnidade);

            this.groupBoxDados.Controls.Add(this.labelCusto);
            this.groupBoxDados.Controls.Add(this.txtCusto);

            this.groupBoxDados.Controls.Add(this.labelEstoque);
            this.groupBoxDados.Controls.Add(this.txtEstoque);

            this.groupBoxDados.Controls.Add(this.labelEstMin);
            this.groupBoxDados.Controls.Add(this.txtEstMin);

            this.groupBoxDados.Controls.Add(this.labelFornecedor);
            this.groupBoxDados.Controls.Add(this.txtFornecedor);
            this.groupBoxDados.Controls.Add(this.btnPesquisarFornecedor);

            this.groupBoxDados.Controls.Add(this.labelObs);
            this.groupBoxDados.Controls.Add(this.txtObservacoes);

            this.groupBoxDados.Location = new System.Drawing.Point(12, 300);
            this.groupBoxDados.Name = "groupBoxDados";
            this.groupBoxDados.Size = new System.Drawing.Size(880, 220);
            this.groupBoxDados.TabIndex = 3;
            this.groupBoxDados.TabStop = false;
            this.groupBoxDados.Text = "Dados do Insumo";

            // labelNome
            this.labelNome.AutoSize = true;
            this.labelNome.Location = new System.Drawing.Point(10, 22);
            this.labelNome.Name = "labelNome";
            this.labelNome.Size = new System.Drawing.Size(38, 13);
            this.labelNome.TabIndex = 0;
            this.labelNome.Text = "Nome:";

            // txtNome
            this.txtNome.Location = new System.Drawing.Point(90, 19);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(760, 20);
            this.txtNome.TabIndex = 1;

            // labelUnidade
            this.labelUnidade.AutoSize = true;
            this.labelUnidade.Location = new System.Drawing.Point(10, 52);
            this.labelUnidade.Name = "labelUnidade";
            this.labelUnidade.Size = new System.Drawing.Size(50, 13);
            this.labelUnidade.TabIndex = 2;
            this.labelUnidade.Text = "Unidade:";

            // cmbUnidade
            this.cmbUnidade.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUnidade.Location = new System.Drawing.Point(90, 49);
            this.cmbUnidade.Name = "cmbUnidade";
            this.cmbUnidade.Size = new System.Drawing.Size(160, 21);
            this.cmbUnidade.TabIndex = 3;

            // labelCusto
            this.labelCusto.AutoSize = true;
            this.labelCusto.Location = new System.Drawing.Point(270, 52);
            this.labelCusto.Name = "labelCusto";
            this.labelCusto.Size = new System.Drawing.Size(74, 13);
            this.labelCusto.TabIndex = 4;
            this.labelCusto.Text = "Custo Médio:";

            // txtCusto
            this.txtCusto.Location = new System.Drawing.Point(350, 49);
            this.txtCusto.Name = "txtCusto";
            this.txtCusto.Size = new System.Drawing.Size(120, 20);
            this.txtCusto.TabIndex = 5;

            // labelEstoque
            this.labelEstoque.AutoSize = true;
            this.labelEstoque.Location = new System.Drawing.Point(490, 52);
            this.labelEstoque.Name = "labelEstoque";
            this.labelEstoque.Size = new System.Drawing.Size(47, 13);
            this.labelEstoque.TabIndex = 6;
            this.labelEstoque.Text = "Estoque:";

            // txtEstoque
            this.txtEstoque.Location = new System.Drawing.Point(545, 49);
            this.txtEstoque.Name = "txtEstoque";
            this.txtEstoque.Size = new System.Drawing.Size(80, 20);
            this.txtEstoque.TabIndex = 7;

            // labelEstMin
            this.labelEstMin.AutoSize = true;
            this.labelEstMin.Location = new System.Drawing.Point(640, 52);
            this.labelEstMin.Name = "labelEstMin";
            this.labelEstMin.Size = new System.Drawing.Size(95, 13);
            this.labelEstMin.TabIndex = 8;
            this.labelEstMin.Text = "Estoque Mínimo:";

            // txtEstMin
            this.txtEstMin.Location = new System.Drawing.Point(740, 49);
            this.txtEstMin.Name = "txtEstMin";
            this.txtEstMin.Size = new System.Drawing.Size(110, 20);
            this.txtEstMin.TabIndex = 9;

            // labelFornecedor
            this.labelFornecedor.AutoSize = true;
            this.labelFornecedor.Location = new System.Drawing.Point(10, 85);
            this.labelFornecedor.Name = "labelFornecedor";
            this.labelFornecedor.Size = new System.Drawing.Size(62, 13);
            this.labelFornecedor.TabIndex = 10;
            this.labelFornecedor.Text = "Fornecedor:";

            // txtFornecedor
            this.txtFornecedor.Location = new System.Drawing.Point(90, 82);
            this.txtFornecedor.Name = "txtFornecedor";
            this.txtFornecedor.ReadOnly = true;
            this.txtFornecedor.Size = new System.Drawing.Size(650, 20);
            this.txtFornecedor.TabIndex = 11;

            // btnPesquisarFornecedor
            this.btnPesquisarFornecedor.Location = new System.Drawing.Point(750, 80);
            this.btnPesquisarFornecedor.Name = "btnPesquisarFornecedor";
            this.btnPesquisarFornecedor.Size = new System.Drawing.Size(75, 23);
            this.btnPesquisarFornecedor.TabIndex = 12;
            this.btnPesquisarFornecedor.Text = "Pesquisar";
            this.btnPesquisarFornecedor.UseVisualStyleBackColor = true;
            this.btnPesquisarFornecedor.Click += new System.EventHandler(this.btnPesquisarFornecedor_Click);

            // labelObs
            this.labelObs.AutoSize = true;
            this.labelObs.Location = new System.Drawing.Point(10, 115);
            this.labelObs.Name = "labelObs";
            this.labelObs.Size = new System.Drawing.Size(73, 13);
            this.labelObs.TabIndex = 13;
            this.labelObs.Text = "Observações:";

            // txtObservacoes
            this.txtObservacoes.Location = new System.Drawing.Point(90, 112);
            this.txtObservacoes.Multiline = true;
            this.txtObservacoes.Name = "txtObservacoes";
            this.txtObservacoes.Size = new System.Drawing.Size(760, 90);
            this.txtObservacoes.TabIndex = 14;

            // Buttons
            this.btnNovo.Location = new System.Drawing.Point(12, 534);
            this.btnNovo.Name = "btnNovo";
            this.btnNovo.Size = new System.Drawing.Size(75, 23);
            this.btnNovo.TabIndex = 15;
            this.btnNovo.Text = "Novo";
            this.btnNovo.UseVisualStyleBackColor = true;
            this.btnNovo.Click += new System.EventHandler(this.btnNovo_Click);

            this.btnSalvar.Location = new System.Drawing.Point(100, 534);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(75, 23);
            this.btnSalvar.TabIndex = 16;
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.UseVisualStyleBackColor = true;
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);

            this.btnEditar.Location = new System.Drawing.Point(190, 534);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(75, 23);
            this.btnEditar.TabIndex = 17;
            this.btnEditar.Text = "Editar";
            this.btnEditar.UseVisualStyleBackColor = true;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);

            this.btnExcluir.Location = new System.Drawing.Point(280, 534);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(75, 23);
            this.btnExcluir.TabIndex = 18;
            this.btnExcluir.Text = "Excluir";
            this.btnExcluir.UseVisualStyleBackColor = true;
            this.btnExcluir.Click += new System.EventHandler(this.btnExcluir_Click);

            this.btnFechar.Location = new System.Drawing.Point(817, 534);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Size = new System.Drawing.Size(75, 23);
            this.btnFechar.TabIndex = 19;
            this.btnFechar.Text = "Fechar";
            this.btnFechar.UseVisualStyleBackColor = true;
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);

            // FrmInsumos
            this.ClientSize = new System.Drawing.Size(904, 570);
            this.Controls.Add(this.btnFechar);
            this.Controls.Add(this.btnExcluir);
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.btnNovo);
            this.Controls.Add(this.groupBoxDados);
            this.Controls.Add(this.btnPesquisar);
            this.Controls.Add(this.txtPesquisar);
            this.Controls.Add(this.dgvInsumos);
            this.Name = "FrmInsumos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Insumos";
            this.Load += new System.EventHandler(this.FrmInsumos_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvInsumos)).EndInit();
            this.groupBoxDados.ResumeLayout(false);
            this.groupBoxDados.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvInsumos;
        private System.Windows.Forms.TextBox txtPesquisar;
        private System.Windows.Forms.Button btnPesquisar;
        private System.Windows.Forms.GroupBox groupBoxDados;
        private System.Windows.Forms.Label labelNome;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label labelUnidade;
        private System.Windows.Forms.ComboBox cmbUnidade;
        private System.Windows.Forms.Label labelCusto;
        private System.Windows.Forms.TextBox txtCusto;
        private System.Windows.Forms.Label labelEstoque;
        private System.Windows.Forms.TextBox txtEstoque;
        private System.Windows.Forms.Label labelEstMin;
        private System.Windows.Forms.TextBox txtEstMin;
        private System.Windows.Forms.Label labelFornecedor;
        private System.Windows.Forms.TextBox txtFornecedor;
        private System.Windows.Forms.Button btnPesquisarFornecedor;
        private System.Windows.Forms.Label labelObs;
        private System.Windows.Forms.TextBox txtObservacoes;
        private System.Windows.Forms.Button btnNovo;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.Button btnFechar;
    }
}
