using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using PDV_CSharp.Database;

namespace PDV_CSharp
{
    public partial class FrmInsumos : Form
    {
        private int insumoId = 0; // 0 = novo
        private int idFornecedorSelecionado = 0;

        public FrmInsumos()
        {
            InitializeComponent();
        }

        private void FrmInsumos_Load(object sender, EventArgs e)
        {
            CarregarUnidades();
            CarregarGrid();
            LimparCampos();
        }

        private void CarregarUnidades()
        {
            cmbUnidade.Items.Clear();
            // lista padrão
            cmbUnidade.Items.AddRange(new object[] { "kg", "g", "L", "ml", "un" });
            cmbUnidade.SelectedIndex = 0;
        }

        private void CarregarGrid(string filtro = "")
        {
            try
            {
                using (var con = Conexao.Conectar())
                {
                    string sql = @"
                        SELECT i.id,
                               i.nome,
                               i.unidade,
                               i.custo_medio,
                               i.estoque,
                               i.estoque_min,
                               i.id_fornecedor,
                               IFNULL(f.nome, '') AS fornecedor
                        FROM insumos i
                        LEFT JOIN fornecedores f ON f.id = i.id_fornecedor
                    ";

                    if (!string.IsNullOrWhiteSpace(filtro))
                        sql += " WHERE i.nome LIKE @f OR f.nome LIKE @f";

                    sql += " ORDER BY i.nome";

                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    if (!string.IsNullOrWhiteSpace(filtro))
                        cmd.Parameters.AddWithValue("@f", "%" + filtro + "%");

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvInsumos.DataSource = dt;

                    // esconder coluna id_fornecedor se existir e id
                    if (dgvInsumos.Columns.Contains("id")) dgvInsumos.Columns["id"].Visible = false;
                    if (dgvInsumos.Columns.Contains("id_fornecedor")) dgvInsumos.Columns["id_fornecedor"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar insumos: " + ex.Message);
            }
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            CarregarGrid(txtPesquisar.Text.Trim());
        }

        private void LimparCampos()
        {
            insumoId = 0;
            idFornecedorSelecionado = 0;

            txtNome.Clear();
            cmbUnidade.SelectedIndex = 0;
            txtCusto.Text = "0,00";
            txtEstoque.Text = "0,000";
            txtEstMin.Text = "0,000";
            txtFornecedor.Clear();
            txtObservacoes.Clear();
            btnSalvar.Text = "Salvar";
        }

        private bool Validar()
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Informe o nome do insumo.");
                txtNome.Focus();
                return false;
            }

            if (cmbUnidade.SelectedIndex < 0)
            {
                MessageBox.Show("Selecione a unidade.");
                cmbUnidade.Focus();
                return false;
            }

            if (!decimal.TryParse(txtCusto.Text, out decimal custo) || custo < 0)
            {
                MessageBox.Show("Informe um custo válido.");
                txtCusto.Focus();
                return false;
            }

            return true;
        }

        private void btnNovo_Click(object sender, EventArgs e) => LimparCampos();

        private void btnPesquisarFornecedor_Click(object sender, EventArgs e)
        {
            using (FrmPesquisarFornecedor f = new FrmPesquisarFornecedor())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    idFornecedorSelecionado = f.SelectedId;
                    txtFornecedor.Text = f.SelectedName;
                }
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;

            try
            {
                using (var con = Conexao.Conectar())
                {
                    MySqlCommand cmd;
                    if (insumoId == 0)
                    {
                        string sql = @"INSERT INTO insumos 
                            (nome, unidade, custo_medio, estoque, estoque_min, id_fornecedor, observacoes)
                            VALUES (@nome, @unidade, @custo, @estoque, @estmin, @forn, @obs)";
                        cmd = new MySqlCommand(sql, con);
                    }
                    else
                    {
                        string sql = @"UPDATE insumos SET 
                            nome=@nome, unidade=@unidade, custo_medio=@custo, estoque=@estoque, estoque_min=@estmin,
                            id_fornecedor=@forn, observacoes=@obs
                            WHERE id=@id";
                        cmd = new MySqlCommand(sql, con);
                        cmd.Parameters.AddWithValue("@id", insumoId);
                    }

                    cmd.Parameters.AddWithValue("@nome", txtNome.Text.Trim());
                    cmd.Parameters.AddWithValue("@unidade", cmbUnidade.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@custo", decimal.Parse(txtCusto.Text));
                    cmd.Parameters.AddWithValue("@estoque", decimal.Parse(txtEstoque.Text));
                    cmd.Parameters.AddWithValue("@estmin", decimal.Parse(txtEstMin.Text));
                    if (idFornecedorSelecionado > 0)
                        cmd.Parameters.AddWithValue("@forn", idFornecedorSelecionado);
                    else
                        cmd.Parameters.AddWithValue("@forn", DBNull.Value);
                    cmd.Parameters.AddWithValue("@obs", txtObservacoes.Text.Trim());

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Insumo salvo com sucesso!");
                CarregarGrid();
                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar insumo: " + ex.Message);
            }
        }

        private void dgvInsumos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            PreencherEdicao();
        }

        private void PreencherEdicao()
        {
            if (dgvInsumos.SelectedRows.Count == 0) return;

            insumoId = Convert.ToInt32(dgvInsumos.SelectedRows[0].Cells["id"].Value);

            using (var con = Conexao.Conectar())
            {
                string sql = "SELECT * FROM insumos WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", insumoId);
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        txtNome.Text = dr["nome"].ToString();
                        cmbUnidade.SelectedItem = dr["unidade"].ToString();
                        txtCusto.Text = Convert.ToDecimal(dr["custo_medio"]).ToString("F2");
                        txtEstoque.Text = Convert.ToDecimal(dr["estoque"]).ToString("F3");
                        txtEstMin.Text = Convert.ToDecimal(dr["estoque_min"]).ToString("F3");
                        idFornecedorSelecionado = dr["id_fornecedor"] != DBNull.Value ? Convert.ToInt32(dr["id_fornecedor"]) : 0;
                        txtObservacoes.Text = dr["observacoes"] != DBNull.Value ? dr["observacoes"].ToString() : string.Empty;
                    }
                }

                // busca nome do fornecedor (se houver)
                if (idFornecedorSelecionado > 0)
                {
                    string sqlF = "SELECT nome FROM fornecedores WHERE id=@id";
                    MySqlCommand cmdF = new MySqlCommand(sqlF, con);
                    cmdF.Parameters.AddWithValue("@id", idFornecedorSelecionado);
                    object res = cmdF.ExecuteScalar();
                    txtFornecedor.Text = res != null ? res.ToString() : "";
                }
                else
                {
                    txtFornecedor.Text = "";
                }
            }

            btnSalvar.Text = "Atualizar";
        }

        private void btnEditar_Click(object sender, EventArgs e) => PreencherEdicao();

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dgvInsumos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um insumo para excluir.");
                return;
            }

            int id = Convert.ToInt32(dgvInsumos.SelectedRows[0].Cells["id"].Value);

            if (MessageBox.Show("Deseja realmente excluir este insumo?", "Confirmação", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            try
            {
                using (var con = Conexao.Conectar())
                {
                    string sql = "DELETE FROM insumos WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Insumo excluído.");
                CarregarGrid();
                LimparCampos();
            }
            catch (MySqlException mex)
            {
                MessageBox.Show("Erro ao excluir. Verifique vínculos: " + mex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void btnFechar_Click(object sender, EventArgs e) => this.Close();
    }
}

