using MySql.Data.MySqlClient;
using PDV_CSharp.Database;
using System;
using System.Data;
using System.Windows.Forms;

namespace PDV_CSharp
{
    public partial class FrmPesquisarInsumo : Form
    {
        public int InsumoID { get; set; }
        public string InsumoNome { get; set; }
        public string Unidade { get; set; }
        public decimal CustoMedio { get; set; }

        public FrmPesquisarInsumo()
        {
            InitializeComponent();
        }

        private void FrmPesquisarInsumo_Load(object sender, EventArgs e)
        {
            CarregarInsumos();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CarregarInsumos(txtBuscar.Text.Trim());
        }

        private void CarregarInsumos(string filtro = "")
        {
            try
            {
                using (MySqlConnection conn = Conexao.Conectar())
                {
                    string query = @"
                        SELECT id, nome, unidade, custo_medio
                        FROM insumos
                        WHERE nome LIKE @filtro
                        ORDER BY nome ASC";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");

                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());

                    dgvInsumos.DataSource = dt;

                    dgvInsumos.Columns["id"].HeaderText = "Código";
                    dgvInsumos.Columns["nome"].HeaderText = "Insumo";
                    dgvInsumos.Columns["unidade"].HeaderText = "Unid.";
                    dgvInsumos.Columns["custo_medio"].HeaderText = "Custo Médio";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar insumos: " + ex.Message);
            }
        }

        private void dgvInsumos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            InsumoID = Convert.ToInt32(dgvInsumos.CurrentRow.Cells["id"].Value);
            InsumoNome = dgvInsumos.CurrentRow.Cells["nome"].Value.ToString();
            Unidade = dgvInsumos.CurrentRow.Cells["unidade"].Value.ToString();
            CustoMedio = Convert.ToDecimal(dgvInsumos.CurrentRow.Cells["custo_medio"].Value);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
