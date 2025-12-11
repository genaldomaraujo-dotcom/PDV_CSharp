using MySql.Data.MySqlClient;
using PDV_CSharp.Database;
using System;
using System.Data;
using System.Windows.Forms;

namespace PDV_CSharp
{
    public partial class FrmRelatorioVendas : Form
    {
        public FrmRelatorioVendas()
        {
            InitializeComponent();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CarregarVendas();
        }

        private void CarregarVendas()
        {
            using (var con = Conexao.Conectar())
            {
                string sql = @"
            SELECT 
                v.id,
                c.nome AS cliente,
                v.data_venda,
                v.valor_total
            FROM vendas v
            LEFT JOIN clientes c ON c.id = v.id_cliente
            WHERE DATE(v.data_venda) BETWEEN @inicio AND @fim
            ORDER BY v.data_venda DESC";

                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@inicio", dtInicio.Value.Date);
                cmd.Parameters.AddWithValue("@fim", dtFim.Value.Date);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvVendas.DataSource = dt;

                CalcularTotais(dt);
            }
        }


        private void CalcularTotais(DataTable dt)
        {
            decimal soma = 0;

            foreach (DataRow row in dt.Rows)
            {
                soma += Convert.ToDecimal(row["valor_total"]);
            }

            lblTotal.Text = $"Total vendido: R$ {soma:N2}";
        }
    }
}

