// FrmFornecedores.cs CORRIGIDO E ATUALIZADO
using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using PDV_CSharp.Database;

namespace PDV_CSharp
{
    public partial class FrmFornecedores : Form
    {
        private int fornecedorId = 0; // 0 = novo

        public FrmFornecedores()
        {
            InitializeComponent();
        }

        private void FrmFornecedores_Load(object sender, EventArgs e)
        {
            CarregarGrid();
            LimparCampos();
        }

        private void CarregarGrid(string filtro = "")
        {
            try
            {
                using (var con = Conexao.Conectar())
                {
                    string sql = "SELECT id, nome, cnpj, telefone, email, endereco, observacoes FROM fornecedores ";
                    if (!string.IsNullOrWhiteSpace(filtro))
                        sql += " WHERE nome LIKE @f OR cnpj LIKE @f";
                    sql += " ORDER BY nome";

                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    if (!string.IsNullOrWhiteSpace(filtro))
                        cmd.Parameters.AddWithValue("@f", "%" + filtro + "%");

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvFornecedores.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar fornecedores: " + ex.Message);
            }
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            CarregarGrid(txtPesquisar.Text.Trim());
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
            txtNome.Focus();
        }

        private void LimparCampos()
        {
            fornecedorId = 0;
            txtNome.Clear();
            txtCNPJ.Clear();
            txtTelefone.Clear();
            txtEmail.Clear();
            txtEndereco.Clear();
            txtObservacao.Clear();
            btnSalvar.Text = "Salvar";
        }

        private bool Validar()
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Informe o nome do fornecedor.");
                txtNome.Focus();
                return false;
            }
            return true;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;

            try
            {
                using (var con = Conexao.Conectar())
                {
                    string sql;
                    MySqlCommand cmd;

                    if (fornecedorId == 0)
                    {
                        sql = @"INSERT INTO fornecedores (nome, cnpj, telefone, email, endereco, observacoes)
                               VALUES (@nome, @cnpj, @tel, @email, @end, @obs)";
                        cmd = new MySqlCommand(sql, con);
                    }
                    else
                    {
                        sql = @"UPDATE fornecedores SET nome=@nome, cnpj=@cnpj, telefone=@tel, email=@email, endereco=@end, observacoes=@obs
                               WHERE id=@id";
                        cmd = new MySqlCommand(sql, con);
                        cmd.Parameters.AddWithValue("@id", fornecedorId);
                    }

                    cmd.Parameters.AddWithValue("@nome", txtNome.Text.Trim());
                    cmd.Parameters.AddWithValue("@cnpj", txtCNPJ.Text.Trim());
                    cmd.Parameters.AddWithValue("@tel", txtTelefone.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@end", txtEndereco.Text.Trim());
                    cmd.Parameters.AddWithValue("@obs", txtObservacao.Text.Trim());

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Fornecedor salvo com sucesso!");
                CarregarGrid();
                LimparCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message);
            }
        }

        private void dgvFornecedores_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            PreencherEdicao();
        }

        private void PreencherEdicao()
        {
            if (dgvFornecedores.SelectedRows.Count == 0) return;

            fornecedorId = Convert.ToInt32(dgvFornecedores.SelectedRows[0].Cells["id"].Value);

            using (var con = Conexao.Conectar())
            {
                string sql = "SELECT * FROM fornecedores WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", fornecedorId);
                MySqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtNome.Text = dr["nome"].ToString();
                    txtCNPJ.Text = dr["cnpj"].ToString();
                    txtTelefone.Text = dr["telefone"].ToString();
                    txtEmail.Text = dr["email"].ToString();
                    txtEndereco.Text = dr["endereco"].ToString();
                    txtObservacao.Text = dr["observacoes"] != DBNull.Value ? dr["observacoes"].ToString() : string.Empty;
                    btnSalvar.Text = "Atualizar";
                }
                dr.Close();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            PreencherEdicao();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dgvFornecedores.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um fornecedor para excluir.");
                return;
            }

            int id = Convert.ToInt32(dgvFornecedores.SelectedRows[0].Cells["id"].Value);

            if (MessageBox.Show("Deseja realmente excluir este fornecedor?", "Confirmação", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            try
            {
                using (var con = Conexao.Conectar())
                {
                    string sql = "DELETE FROM fornecedores WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Fornecedor excluído.");
                CarregarGrid();
            }
            catch (MySqlException mex)
            {
                MessageBox.Show("Erro ao excluir. Verifique se há registros vinculados (insumos/compras): " + mex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
