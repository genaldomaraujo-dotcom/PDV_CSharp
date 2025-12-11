using MySql.Data.MySqlClient;
using PDV_CSharp.Database;
using System;
using System.Data;
using System.Windows.Forms;

namespace PDV_CSharp
{
    public partial class FrmRelatorioFinanceiro : Form
    {
        public FrmRelatorioFinanceiro()
        {
            InitializeComponent();
        }

        private void btnGerar_Click(object sender, EventArgs e)
        {
            try
            {
                CarregarRelatorio();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao gerar relatório: " + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CarregarRelatorio()
        {
            string sql = @"
                SELECT 
                    cm.id AS ID,
                    cm.id_caixa AS CaixaID,
                    cm.tipo AS Tipo,
                    cm.descricao AS Descricao,
                    cm.valor AS Valor,
                    cm.data_mov AS Data
                FROM caixa_movimentacoes cm
                WHERE cm.data_mov BETWEEN @inicio AND @fim
            ";

            // filtro de tipo
            if (chkEntradas.Checked && !chkSaidas.Checked)
                sql += " AND cm.tipo = 'entrada' ";

            if (!chkEntradas.Checked && chkSaidas.Checked)
                sql += " AND cm.tipo = 'saida' ";

            if (!chkEntradas.Checked && !chkSaidas.Checked)
            {
                MessageBox.Show("Selecione pelo menos um tipo de movimento.");
                return;
            }

            sql += " ORDER BY cm.data_mov ASC";


            using (var con = Conexao.Conectar())
            {
                using (var cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@inicio", dtInicio.Value.Date);
                    cmd.Parameters.AddWithValue("@fim", dtFim.Value.Date.AddDays(1).AddSeconds(-1));

                    var da = new MySqlDataAdapter(cmd);
                    var dt = new DataTable();

                    da.Fill(dt);
                    dgvRelatorio.DataSource = dt;
                }
            }

            AjustarColunas();
            CalcularTotais();
        }

        private void AjustarColunas()
        {
            if (dgvRelatorio.Columns.Count == 0) return;

            dgvRelatorio.Columns["ID"].Width = 60;

            dgvRelatorio.Columns["CaixaID"].HeaderText = "Caixa";
            dgvRelatorio.Columns["CaixaID"].Width = 60;

            dgvRelatorio.Columns["Tipo"].Width = 80;

            dgvRelatorio.Columns["Descricao"].Width = 350;

            dgvRelatorio.Columns["Valor"].DefaultCellStyle.Format = "C2";
            dgvRelatorio.Columns["Valor"].Width = 120;

            dgvRelatorio.Columns["Data"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgvRelatorio.Columns["Data"].Width = 160;
        }

        private void CalcularTotais()
        {
            decimal totalEntradas = 0;
            decimal totalSaidas = 0;

            foreach (DataGridViewRow row in dgvRelatorio.Rows)
            {
                if (row.IsNewRow) continue;

                string tipo = row.Cells["Tipo"].Value.ToString();
                decimal valor = Convert.ToDecimal(row.Cells["Valor"].Value);

                if (tipo == "entrada")
                    totalEntradas += valor;
                else if (tipo == "saida")
                    totalSaidas += valor;
            }

            decimal saldo = totalEntradas - totalSaidas;

            // atualiza labels
            lblTotalEntradas.Text = totalEntradas.ToString("C2");
            lblTotalSaidas.Text = totalSaidas.ToString("C2");
            lblSaldoFinal.Text = saldo.ToString("C2");

            // cor do saldo
            if (saldo >= 0)
                lblSaldoFinal.ForeColor = System.Drawing.Color.DarkGreen;
            else
                lblSaldoFinal.ForeColor = System.Drawing.Color.DarkRed;
        }
    }
}
