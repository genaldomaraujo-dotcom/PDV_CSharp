using MySql.Data.MySqlClient;
using PDV_CSharp.Database;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PDV_CSharp
{
    public partial class FrmHistoricoCaixas : Form
    {
        public FrmHistoricoCaixas()
        {
            InitializeComponent();
            dtInicial.Value = DateTime.Now.AddDays(-7);
            dtFinal.Value = DateTime.Now;
            CarregarUsuarios();
        }

        private void CarregarUsuarios()
        {
            using (var con = Conexao.Conectar())
            {
                string sql = "SELECT id, nome FROM usuarios ORDER BY nome";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbUsuario.DataSource = dt;
                cmbUsuario.DisplayMember = "nome";
                cmbUsuario.ValueMember = "id";
                cmbUsuario.SelectedIndex = -1;
            }
        }

        private void CarregarCaixas()
        {
            using (var con = Conexao.Conectar())
            {
                string sql = @"
                    SELECT 
                        c.id,
                        c.data_abertura,
                        c.data_fechamento,
                        c.valor_abertura,
                        c.valor_fechamento,
                        COALESCE((SELECT SUM(valor_total) FROM vendas v 
                                   WHERE v.data_venda BETWEEN c.data_abertura AND c.data_fechamento), 0) AS total_vendas,
                        u.nome AS usuario,
                        c.status
                    FROM caixa c
                    LEFT JOIN usuarios u ON u.id = c.id_usuario
                    WHERE c.data_abertura BETWEEN @ini AND @fim
                ";

                if (cmbUsuario.SelectedIndex >= 0)
                    sql += " AND c.id_usuario = @user";

                sql += " ORDER BY c.data_abertura DESC";

                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@ini", dtInicial.Value.Date);
                cmd.Parameters.AddWithValue("@fim", dtFinal.Value.Date.AddDays(1));

                if (cmbUsuario.SelectedIndex >= 0)
                    cmd.Parameters.AddWithValue("@user", cmbUsuario.SelectedValue);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable tabela = new DataTable();
                da.Fill(tabela);

                dgvCaixas.DataSource = tabela;
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CarregarCaixas();
        }

        private void btnDetalhes_Click(object sender, EventArgs e)
        {
            if (dgvCaixas.Rows.Count == 0)
            {
                MessageBox.Show("Nenhum caixa selecionado.");
                return;
            }

            int idCaixa = Convert.ToInt32(dgvCaixas.CurrentRow.Cells["id"].Value);

            FrmRelatorioCaixa rel = new FrmRelatorioCaixa(idCaixa);
            rel.ShowDialog();
        }

        

    }
}
