using MySql.Data.MySqlClient;
using PDV_CSharp.Database;
using System;
using System.Windows.Forms;

namespace PDV_CSharp
{
    public partial class FrmSangria : Form
    {
        int idCaixa;

        public FrmSangria(int idCaixaAtual)
        {
            InitializeComponent();
            idCaixa = idCaixaAtual;
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtValor.Text, out decimal valor))
            {
                MessageBox.Show("Informe um valor válido!");
                return;
            }

            if (valor <= 0)
            {
                MessageBox.Show("O valor deve ser maior que 0!");
                return;
            }

            using (var con = Conexao.Conectar())
            {
                string sql = @"
                INSERT INTO caixa_movimentacoes (id_caixa, tipo, descricao, valor, data_mov)
                VALUES (@id, 'saida', @desc, @valor, NOW())";

                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", idCaixa);
                cmd.Parameters.AddWithValue("@desc", txtDescricao.Text.Trim());
                cmd.Parameters.AddWithValue("@valor", -valor); // SANGRIA → VALOR NEGATIVO
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Sangria registrada!");
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
