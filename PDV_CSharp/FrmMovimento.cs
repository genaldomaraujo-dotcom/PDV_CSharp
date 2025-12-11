using MySql.Data.MySqlClient;
using PDV_CSharp.Database;
using System;
using System.Windows.Forms;

namespace PDV_CSharp
{
    public partial class FrmMovimento : Form
    {
        string tipo;
        int idCaixa;

        public FrmMovimento(string tipoMov, int caixa)
        {
            InitializeComponent();
            tipo = tipoMov;
            idCaixa = caixa;
            lblTipo.Text = tipoMov.ToUpper();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtValor.Text, out decimal valor))
            {
                MessageBox.Show("Valor inválido!");
                return;
            }

            using (var con = Conexao.Conectar())
            {
                string sql = "INSERT INTO caixa_movimentacoes (id_caixa, tipo, descricao, valor) VALUES (@id, @tipo, @desc, @valor)";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", idCaixa);
                cmd.Parameters.AddWithValue("@tipo", tipo);
                cmd.Parameters.AddWithValue("@desc", txtDescricao.Text);
                cmd.Parameters.AddWithValue("@valor", valor);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Movimentação registrada!");
            this.Close();
        }
    }
}
