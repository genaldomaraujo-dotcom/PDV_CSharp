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
    public partial class FrmBuscaProduto : Form
    {
        public int ProdutoID { get; private set; }
        public string ProdutoNome { get; private set; }
        public decimal Preco { get; private set; }

        public FrmBuscaProduto()
        {
            InitializeComponent();
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            using (var con = Conexao.Conectar())
            {
                string sql = "SELECT id, descricao, preco FROM produtos WHERE descricao LIKE @descricao ORDER BY descricao";

                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@descricao", "%" + txtPesquisa.Text + "%");

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvProdutos.DataSource = dt;
            }
        }


        private void btnSelecionar_Click(object sender, EventArgs e)
        {
            if (dgvProdutos.SelectedRows.Count > 0)
            {
                ProdutoID = Convert.ToInt32(dgvProdutos.SelectedRows[0].Cells["id"].Value);
                ProdutoNome = dgvProdutos.SelectedRows[0].Cells["descricao"].Value.ToString();
                Preco = Convert.ToDecimal(dgvProdutos.SelectedRows[0].Cells["preco"].Value);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
