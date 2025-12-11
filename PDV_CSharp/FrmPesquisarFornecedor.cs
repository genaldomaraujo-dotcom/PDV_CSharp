using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using PDV_CSharp.Database;

namespace PDV_CSharp
{
    public partial class FrmPesquisarFornecedor : Form
    {
        public int SelectedId { get; private set; }
        public string SelectedName { get; private set; }

        public FrmPesquisarFornecedor()
        {
            InitializeComponent();
        }

        private void FrmPesquisarFornecedor_Load(object sender, EventArgs e)
        {
            CarregarGrid();
        }

        private void CarregarGrid(string filtro = "")
        {
            try
            {
                using (var con = Conexao.Conectar())
                {
                    string sql = "SELECT id, nome, cnpj, telefone, email, endereco FROM fornecedores";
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

        private void dgvFornecedores_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvFornecedores.SelectedRows.Count == 0) return;

            SelectedId = Convert.ToInt32(dgvFornecedores.SelectedRows[0].Cells["id"].Value);
            SelectedName = dgvFornecedores.SelectedRows[0].Cells["nome"].Value.ToString();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
