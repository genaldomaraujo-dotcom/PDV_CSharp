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
    public partial class FrmBuscaCliente : Form
    {
        public int ClienteID { get; private set; }
        public string ClienteNome { get; private set; }

        public FrmBuscaCliente()
        {
            InitializeComponent();
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            using (var con = Conexao.Conectar())
            {
                string sql = "SELECT id, nome FROM clientes WHERE nome LIKE @nome ORDER BY nome";

                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@nome", "%" + txtPesquisa.Text + "%");

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvClientes.DataSource = dt;
            }
        }

        private void btnSelecionar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count > 0)
            {
                ClienteID = Convert.ToInt32(dgvClientes.SelectedRows[0].Cells["id"].Value);
                ClienteNome = dgvClientes.SelectedRows[0].Cells["nome"].Value.ToString();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}