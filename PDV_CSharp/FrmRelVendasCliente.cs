using MySql.Data.MySqlClient;
using PDV_CSharp.Database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PDV_CSharp
{
    public partial class FrmRelVendasCliente : Form
    {
        public FrmRelVendasCliente()
        {
            InitializeComponent();
        }
        private void CarregarVendasPorCliente()
        {
            using (var con = Conexao.Conectar())
            {
                string sql = @"
            SELECT 
                c.nome AS cliente,
                COUNT(v.id) AS total_vendas,
                SUM(v.valor_total) AS total_valor
            FROM vendas v
            LEFT JOIN clientes c ON c.id = v.id_cliente
            WHERE DATE(v.data_venda) BETWEEN @inicio AND @fim
            GROUP BY c.nome
            ORDER BY total_valor DESC";

                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@inicio", dtInicio.Value.Date);
                cmd.Parameters.AddWithValue("@fim", dtFim.Value.Date);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvRelatorio.DataSource = dt;
                FormatarRelatorio();
            }
        }
        private void FormatarRelatorio()
        {
            if (dgvRelatorio.Columns.Count == 0) return;

            dgvRelatorio.Columns["cliente"].HeaderText = "Cliente";
            dgvRelatorio.Columns["total_vendas"].HeaderText = "Qtd. Vendas";
            dgvRelatorio.Columns["total_valor"].HeaderText = "Total (R$)";

            dgvRelatorio.Columns["total_valor"].DefaultCellStyle.Format = "N2";
            dgvRelatorio.Columns["total_valor"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CarregarVendasPorCliente();
        }
    }
}
