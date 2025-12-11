using MySql.Data.MySqlClient;
using PDV_CSharp.Database;
using System;
using System.Data;
using System.Windows.Forms;

namespace PDV_CSharp
{
    public partial class FrmReceitas : Form
    {
        private int receitaId = 0; // 0 = nova
        public FrmReceitas()
        {
            InitializeComponent();
        }

        private void FrmReceitas_Load(object sender, EventArgs e)
        {
            ConfigurarGridReceitas();
            ConfigurarGridItens();
            CarregarReceitas();
            LimparCampos();
        }

        private void ConfigurarGridReceitas()
        {
            dgvReceitas.Columns.Clear();
            dgvReceitas.Columns.Add("id", "ID");
            dgvReceitas.Columns["id"].Visible = false;
            dgvReceitas.Columns.Add("nome", "Nome");
            dgvReceitas.Columns.Add("categoria", "Categoria");
            dgvReceitas.Columns.Add("rendimento", "Rendimento");
        }

        private void ConfigurarGridItens()
        {
            dgvItens.Columns.Clear();
            dgvItens.Columns.Add("id", "ID");
            dgvItens.Columns["id"].Visible = false;
            dgvItens.Columns.Add("id_insumo", "id_insumo");
            dgvItens.Columns["id_insumo"].Visible = false;
            dgvItens.Columns.Add("insumo", "Insumo");
            dgvItens.Columns.Add("unidade", "Unidade");
            dgvItens.Columns.Add("quantidade", "Quantidade");
            dgvItens.Columns.Add("custo_unitario", "Custo Unit.");
            dgvItens.Columns.Add("subtotal", "Subtotal");

            // formatting (strings to align right not required here but could be set)
        }

        private void CarregarReceitas(string filtro = "")
        {
            try
            {
                using (var con = Conexao.Conectar())
                {
                    string sql = "SELECT id, nome, categoria, rendimento FROM receitas ";
                    if (!string.IsNullOrWhiteSpace(filtro))
                        sql += " WHERE nome LIKE @f OR categoria LIKE @f ";
                    sql += " ORDER BY nome";

                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    if (!string.IsNullOrWhiteSpace(filtro))
                        cmd.Parameters.AddWithValue("@f", "%" + filtro + "%");

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvReceitas.Rows.Clear();
                    foreach (DataRow r in dt.Rows)
                    {
                        dgvReceitas.Rows.Add(r["id"], r["nome"], r["categoria"], r["rendimento"]);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar receitas: " + ex.Message);
            }
        }

        private void btnPesquisarReceita_Click(object sender, EventArgs e)
        {
            CarregarReceitas(txtPesquisar.Text.Trim());
        }

        private void LimparCampos()
        {
            receitaId = 0;
            txtNome.Clear();
            txtCategoria.Clear();
            txtRendimento.Clear();
            txtCustoTotal.Text = "R$ 0,00";
            txtMargem.Text = "20";
            txtPrecoSugerido.Text = "R$ 0,00";
            dgvItens.Rows.Clear();
            btnSalvar.Text = "Salvar Receita";
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void dgvReceitas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            PreencherEdicao();
        }

        private void PreencherEdicao()
        {
            if (dgvReceitas.SelectedRows.Count == 0) return;
            receitaId = Convert.ToInt32(dgvReceitas.SelectedRows[0].Cells["id"].Value);

            using (var con = Conexao.Conectar())
            {
                string sql = "SELECT * FROM receitas WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", receitaId);
                MySqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtNome.Text = dr["nome"].ToString();
                    txtCategoria.Text = dr["categoria"].ToString();
                    txtRendimento.Text = dr["rendimento"].ToString();
                    txtMargem.Text = dr["margem"] != DBNull.Value ? dr["margem"].ToString() : "20";
                }
                dr.Close();

                // carregar itens da receita
                string sqlItens = @"
                    SELECT ri.id, ri.id_insumo, i.nome AS insumo, i.unidade, ri.quantidade, i.custo_medio
                    FROM receitas_itens ri
                    JOIN insumos i ON i.id = ri.id_insumo
                    WHERE ri.id_receita = @id";

                MySqlCommand cmdItens = new MySqlCommand(sqlItens, con);
                cmdItens.Parameters.AddWithValue("@id", receitaId);
                MySqlDataAdapter da = new MySqlDataAdapter(cmdItens);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvItens.Rows.Clear();
                decimal total = 0m;
                foreach (DataRow r in dt.Rows)
                {
                    decimal qtd = Convert.ToDecimal(r["quantidade"]);
                    decimal custo = Convert.ToDecimal(r["custo_medio"]);
                    decimal subtotal = qtd * custo;
                    dgvItens.Rows.Add(r["id"], r["id_insumo"], r["insumo"], r["unidade"], qtd, custo.ToString("F2"), subtotal.ToString("F2"));
                    total += subtotal;
                }

                txtCustoTotal.Text = total.ToString("C2");
                AtualizarPrecoSugerido();
                btnSalvar.Text = "Atualizar Receita";
            }
        }

        private void btnAdicionarItem_Click(object sender, EventArgs e)
        {
            using (FrmPesquisarInsumo f = new FrmPesquisarInsumo())
            {
                if (f.ShowDialog() != DialogResult.OK)
                    return;

                // Dados retornados da seleção do insumo
                int insumoId = f.InsumoID;
                string insumoNome = f.InsumoNome;
                string unidadeBase = f.Unidade;   // unidade original do insumo
                decimal custoMedio = f.CustoMedio;

                // Abre o formulário FrmQuantidade
                using (FrmQuantidade fq = new FrmQuantidade(unidadeBase, custoMedio))
                {
                    if (fq.ShowDialog() != DialogResult.OK)
                        return;

                    // Quantidade padronizada (convertida para a mesma unidade do insumo)
                    decimal quantidadePadronizada = fq.QuantidadePadronizada;
                    string unidadeUsadaNaReceita = fq.UnidadeSelecionada;

                    if (quantidadePadronizada <= 0)
                    {
                        MessageBox.Show("Quantidade inválida.");
                        return;
                    }

                    decimal subtotal = quantidadePadronizada * custoMedio;

                    dgvItens.Rows.Add(
                        0,                   // ID interno
                        insumoId,
                        insumoNome,
                        unidadeUsadaNaReceita,  // unidade que o usuário informou
                        quantidadePadronizada,
                        custoMedio.ToString("F2"),
                        subtotal.ToString("F2")
                    );

                    RecalcularCustoTotal();
                }
            }
        }



        private void btnEditarItem_Click(object sender, EventArgs e)
        {
            if (dgvItens.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um item para editar.");
                return;
            }

            var row = dgvItens.SelectedRows[0];
            int insumoId = Convert.ToInt32(row.Cells["id_insumo"].Value);
            string insumoNome = row.Cells["insumo"].Value.ToString();
            string unidade = row.Cells["unidade"].Value.ToString();
            decimal custoUnit = Convert.ToDecimal(row.Cells["custo_unitario"].Value);
            decimal quantidade = Convert.ToDecimal(row.Cells["quantidade"].Value);

            string input = Microsoft.VisualBasic.Interaction.InputBox("Quantidade utilizada:", "Quantidade", quantidade.ToString());
            if (!decimal.TryParse(input, out decimal novaQtd) || novaQtd <= 0)
            {
                MessageBox.Show("Quantidade inválida.");
                return;
            }

            decimal novoSubtotal = novaQtd * custoUnit;
            row.Cells["quantidade"].Value = novaQtd;
            row.Cells["subtotal"].Value = novoSubtotal.ToString("F2");
            RecalcularCustoTotal();
        }

        private void btnRemoverItem_Click(object sender, EventArgs e)
        {
            if (dgvItens.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um item para remover.");
                return;
            }
            dgvItens.Rows.RemoveAt(dgvItens.SelectedRows[0].Index);
            RecalcularCustoTotal();
        }

        private void RecalcularCustoTotal()
        {
            decimal total = 0m;
            foreach (DataGridViewRow row in dgvItens.Rows)
            {
                if (row.IsNewRow) continue;
                if (decimal.TryParse(row.Cells["subtotal"].Value?.ToString(), out decimal s))
                    total += s;
            }
            txtCustoTotal.Text = total.ToString("C2");
            AtualizarPrecoSugerido();
        }

        private void AtualizarPrecoSugerido()
        {
            if (!decimal.TryParse(txtCustoTotal.Text.Replace("R$", "").Trim(), out decimal custo))
                custo = 0m;
            if (!decimal.TryParse(txtMargem.Text.Trim(), out decimal margem))
                margem = 0m;

            decimal preco = custo * (1 + margem / 100m);
            txtPrecoSugerido.Text = preco.ToString("C2");
        }

        private void txtMargem_Leave(object sender, EventArgs e)
        {
            AtualizarPrecoSugerido();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Informe o nome da receita.");
                return;
            }

            if (dgvItens.Rows.Count == 0)
            {
                MessageBox.Show("Adicione pelo menos um item.");
                return;
            }

            try
            {
                using (var con = Conexao.Conectar())
                {
                    MySqlTransaction tr = con.BeginTransaction();

                    if (receitaId == 0)
                    {
                        string sqlIns = "INSERT INTO receitas (nome, categoria, rendimento, custo_total, preco_sugerido, margem) " +
                                        "VALUES (@nome, @cat, @rend, @custo, @preco, @margem)";
                        MySqlCommand cmdIns = new MySqlCommand(sqlIns, con, tr);
                        cmdIns.Parameters.AddWithValue("@nome", txtNome.Text.Trim());
                        cmdIns.Parameters.AddWithValue("@cat", txtCategoria.Text.Trim());
                        cmdIns.Parameters.AddWithValue("@rend", txtRendimento.Text.Trim());

                        decimal custoTotal = ParseCurrencyToDecimal(txtCustoTotal.Text);
                        decimal precoSug = ParseCurrencyToDecimal(txtPrecoSugerido.Text);
                        decimal margem = decimal.TryParse(txtMargem.Text.Trim(), out decimal mtmp) ? mtmp : 0m;

                        cmdIns.Parameters.AddWithValue("@custo", custoTotal);
                        cmdIns.Parameters.AddWithValue("@preco", precoSug);
                        cmdIns.Parameters.AddWithValue("@margem", margem);
                        cmdIns.ExecuteNonQuery();
                        receitaId = (int)cmdIns.LastInsertedId;
                    }
                    else
                    {
                        string sqlUpd = "UPDATE receitas SET nome=@nome, categoria=@cat, rendimento=@rend, custo_total=@custo, preco_sugerido=@preco, margem=@margem WHERE id=@id";
                        MySqlCommand cmdUpd = new MySqlCommand(sqlUpd, con, tr);
                        cmdUpd.Parameters.AddWithValue("@nome", txtNome.Text.Trim());
                        cmdUpd.Parameters.AddWithValue("@cat", txtCategoria.Text.Trim());
                        cmdUpd.Parameters.AddWithValue("@rend", txtRendimento.Text.Trim());
                        decimal custoTotal = ParseCurrencyToDecimal(txtCustoTotal.Text);
                        decimal precoSug = ParseCurrencyToDecimal(txtPrecoSugerido.Text);
                        decimal margem = decimal.TryParse(txtMargem.Text.Trim(), out decimal mtmp) ? mtmp : 0m;
                        cmdUpd.Parameters.AddWithValue("@custo", custoTotal);
                        cmdUpd.Parameters.AddWithValue("@preco", precoSug);
                        cmdUpd.Parameters.AddWithValue("@margem", margem);
                        cmdUpd.Parameters.AddWithValue("@id", receitaId);
                        cmdUpd.ExecuteNonQuery();

                        // remover itens antigos (simplifica atualização)
                        string del = "DELETE FROM receitas_itens WHERE id_receita = @id";
                        MySqlCommand cmdDel = new MySqlCommand(del, con, tr);
                        cmdDel.Parameters.AddWithValue("@id", receitaId);
                        cmdDel.ExecuteNonQuery();
                    }

                    // inserir itens atuais
                    string sqlItem = "INSERT INTO receitas_itens (id_receita, id_insumo, quantidade) VALUES (@rid, @iid, @q)";
                    foreach (DataGridViewRow row in dgvItens.Rows)
                    {
                        if (row.IsNewRow) continue;
                        int id_insumo = Convert.ToInt32(row.Cells["id_insumo"].Value);
                        decimal qtd = Convert.ToDecimal(row.Cells["quantidade"].Value);
                        MySqlCommand cmdItem = new MySqlCommand(sqlItem, con, tr);
                        cmdItem.Parameters.AddWithValue("@rid", receitaId);
                        cmdItem.Parameters.AddWithValue("@iid", id_insumo);
                        cmdItem.Parameters.AddWithValue("@q", qtd);
                        cmdItem.ExecuteNonQuery();
                    }

                    tr.Commit();
                }

                MessageBox.Show("Receita salva com sucesso!");
                CarregarReceitas();
                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message);
            }
        }

        private decimal ParseCurrencyToDecimal(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0m;
            s = s.Replace("R$", "").Replace(".", "").Replace(",", ".").Trim();
            if (decimal.TryParse(s, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal v))
                return v;
            return 0m;
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
