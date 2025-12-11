using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using PDV_CSharp.Database;

namespace PDV_CSharp
{
    public partial class FrmVendas : Form
    {
        // variáveis do formulário
        int idClienteSelecionado = 0;
        int idProdutoSelecionado = 0;
        decimal precoProduto = 0m;

        public FrmVendas()
        {
            InitializeComponent();
        }

        private void FrmVendas_Load(object sender, EventArgs e)
        {
            // BLOQUEIO SE NÃO EXISTE CAIXA ABERTO
            if (Sessao.IdCaixaAberto == 0)
            {
                MessageBox.Show("Não é possível realizar vendas sem abrir o caixa!",
                                "Caixa Fechado",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                this.Close();  // impede o usuário de vender
                return;
            }
            ConfigurarGrid();
            AtualizarTotal();
        }

        private void ConfigurarGrid()
        {
            dgvItens.Columns.Clear();

            // idProduto (oculto)
            var colId = new DataGridViewTextBoxColumn();
            colId.Name = "idProduto";
            colId.HeaderText = "ID";
            colId.Visible = false;
            dgvItens.Columns.Add(colId);

            dgvItens.Columns.Add("descricao", "Produto");
            dgvItens.Columns.Add("quantidade", "Qtd");
            dgvItens.Columns.Add("precoUnitario", "Preço Unit.");
            dgvItens.Columns.Add("subtotal", "Subtotal");

            dgvItens.Columns["quantidade"].Width = 60;
            dgvItens.Columns["precoUnitario"].Width = 90;
            dgvItens.Columns["subtotal"].Width = 100;

            dgvItens.Columns["precoUnitario"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvItens.Columns["subtotal"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        // --- BUSCA CLIENTE ---
        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            using (FrmBuscaCliente f = new FrmBuscaCliente())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    idClienteSelecionado = f.ClienteID;
                    txtCliente.Text = f.ClienteNome;
                }
            }
        }

        // --- BUSCA PRODUTO ---
        private void btnBuscarProduto_Click(object sender, EventArgs e)
        {
            using (FrmBuscaProduto f = new FrmBuscaProduto())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    idProdutoSelecionado = f.ProdutoID;
                    txtProduto.Text = f.ProdutoNome;
                    precoProduto = f.Preco;
                    txtPreco.Text = precoProduto.ToString("N2");
                    txtQuantidade.Text = "1";
                }
            }
        }

        // --- ADICIONAR ITEM ---
        private void btnAdicionarItem_Click(object sender, EventArgs e)
        {
            if (idProdutoSelecionado == 0)
            {
                MessageBox.Show("Selecione um produto primeiro.");
                return;
            }

            if (!int.TryParse(txtQuantidade.Text, out int qtd) || qtd <= 0)
            {
                MessageBox.Show("Quantidade inválida.");
                return;
            }

            // verificar estoque antes de adicionar (consulta rápida)
            if (!VerificarEstoqueDisponivel(idProdutoSelecionado, qtd))
            {
                MessageBox.Show("Quantidade solicitada maior que o estoque disponível.");
                return;
            }

            decimal subtotal = precoProduto * qtd;

            dgvItens.Rows.Add(idProdutoSelecionado, txtProduto.Text, qtd, precoProduto.ToString("F2"), subtotal.ToString("F2"));

            // limpar seleção do produto para próxima busca (opcional)
            idProdutoSelecionado = 0;
            txtProduto.Clear();
            txtPreco.Clear();
            txtQuantidade.Text = "1";

            AtualizarTotal();
        }

        private bool VerificarEstoqueDisponivel(int idProduto, int qtdSolicitada)
        {
            using (var con = Conexao.Conectar())
            {
                string sql = "SELECT estoque FROM produtos WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", idProduto);

                object result = cmd.ExecuteScalar();
                if (result == null) return false;
                int estoque = Convert.ToInt32(result);
                return qtdSolicitada <= estoque;
            }
        }

        // --- REMOVER ITEM ---
        private void btnRemoverItem_Click(object sender, EventArgs e)
        {
            if (dgvItens.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um item para remover.");
                return;
            }

            dgvItens.Rows.RemoveAt(dgvItens.SelectedRows[0].Index);
            AtualizarTotal();
        }

        // --- ATUALIZAR TOTAL ---
        private void AtualizarTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dgvItens.Rows)
            {
                if (row.IsNewRow) continue;
                var cell = row.Cells["subtotal"].Value;
                if (cell == null) continue;
                if (decimal.TryParse(cell.ToString(), out decimal v))
                    total += v;
            }

            lblTotalGeral.Text = $"Total: R$ {total:N2}";
        }

        // --- FINALIZAR VENDA ---
        private void btnFinalizarVenda_Click(object sender, EventArgs e)
        {
            if (Sessao.IdCaixaAberto == 0)
            {
                MessageBox.Show("A venda não pode ser finalizada porque o caixa está fechado!",
                                "Erro",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }


            if (idClienteSelecionado == 0)
            {
                MessageBox.Show("Selecione um cliente antes de finalizar a venda.");
                return;
            }

            if (dgvItens.Rows.Count == 0)
            {
                MessageBox.Show("Adicione itens antes de finalizar a venda.");
                return;
            }

            decimal totalGeral = 0;
            foreach (DataGridViewRow r in dgvItens.Rows)
            {
                if (r.IsNewRow) continue;
                totalGeral += Convert.ToDecimal(r.Cells["subtotal"].Value);
            }

            try
            {
                using (var con = Conexao.Conectar())
                {
                    // NÃO chamar con.Open() pois Conexao.Conectar() já abre a conexão
                    MySqlTransaction trans = con.BeginTransaction();

                    // Inserir venda
                    string sqlVenda = @"INSERT INTO vendas 
                         (id_cliente, id_usuario, valor_total, id_caixa) 
                         VALUES (@cliente, @usuario, @total, @caixa)";

                    MySqlCommand cmdVenda = new MySqlCommand(sqlVenda, con, trans);
                    cmdVenda.Parameters.AddWithValue("@cliente", idClienteSelecionado);
                    cmdVenda.Parameters.AddWithValue("@usuario", 1); // ajuste para id do usuário logado
                    cmdVenda.Parameters.AddWithValue("@total", totalGeral);
                    cmdVenda.Parameters.AddWithValue("@caixa", Sessao.IdCaixaAberto);

                    cmdVenda.ExecuteNonQuery();

                    long idVenda = cmdVenda.LastInsertedId;

                    // Inserir itens e atualizar estoque
                    foreach (DataGridViewRow row in dgvItens.Rows)
                    {
                        if (row.IsNewRow) continue;

                        int idProd = Convert.ToInt32(row.Cells["idProduto"].Value);
                        int qtd = Convert.ToInt32(row.Cells["quantidade"].Value);
                        decimal preco = Convert.ToDecimal(row.Cells["precoUnitario"].Value);

                        string sqlItem = "INSERT INTO itens_venda (id_venda, id_produto, quantidade, preco_unitario) VALUES (@v, @p, @q, @pre)";
                        MySqlCommand cmdItem = new MySqlCommand(sqlItem, con, trans);
                        cmdItem.Parameters.AddWithValue("@v", idVenda);
                        cmdItem.Parameters.AddWithValue("@p", idProd);
                        cmdItem.Parameters.AddWithValue("@q", qtd);
                        cmdItem.Parameters.AddWithValue("@pre", preco);
                        cmdItem.ExecuteNonQuery();

                        // atualizar estoque
                        string sqlEst = "UPDATE produtos SET estoque = estoque - @q WHERE id = @id";
                        MySqlCommand cmdEst = new MySqlCommand(sqlEst, con, trans);
                        cmdEst.Parameters.AddWithValue("@q", qtd);
                        cmdEst.Parameters.AddWithValue("@id", idProd);
                        cmdEst.ExecuteNonQuery();
                    }

                    trans.Commit();

                    MessageBox.Show("Venda finalizada com sucesso!");
                    dgvItens.Rows.Clear();
                    AtualizarTotal();
                    idClienteSelecionado = 0;
                    txtCliente.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao finalizar venda: " + ex.Message);
            }
        }
    }
}
