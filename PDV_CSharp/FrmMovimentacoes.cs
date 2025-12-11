using MySql.Data.MySqlClient;
using PDV_CSharp.Database;
using System;
using System.Data;
using System.Windows.Forms;

namespace PDV_CSharp
{
    public partial class FrmMovimentacoes : Form
    {
        private int idCaixaAtual;

        public FrmMovimentacoes(int idCaixa)
        {
            InitializeComponent();
            idCaixaAtual = idCaixa;

            lblCaixa.Text = "Movimentações do Caixa Nº " + idCaixaAtual;
            CarregarMovimentacoes();
        }

        private void CarregarMovimentacoes()
        {
            using (var con = Conexao.Conectar())
            {
                string sql = @"
                    SELECT 
                        id,
                        tipo,
                        valor,
                        descricao,
                        data_mov
                    FROM caixa_movimentacoes
                    WHERE id_caixa = @id
                    ORDER BY id DESC";

                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", idCaixaAtual);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvMov.DataSource = dt;
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (cbTipo.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione o tipo (Entrada ou Saída).");
                return;
            }

            if (!decimal.TryParse(txtValor.Text, out decimal valor) || valor <= 0)
            {
                MessageBox.Show("Digite um valor válido.");
                return;
            }

            string descricao = txtDescricao.Text.Trim();
            if (descricao == "")
            {
                MessageBox.Show("Digite uma descrição.");
                return;
            }

            using (var con = Conexao.Conectar())
            {
                string sql = @"
                    INSERT INTO caixa_movimentacoes (id_caixa, tipo, valor, descricao, data_mov)
                    VALUES (@id, @tipo, @valor, @desc, NOW())";

                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", idCaixaAtual);
                cmd.Parameters.AddWithValue("@tipo", cbTipo.Text.ToLower());
                cmd.Parameters.AddWithValue("@valor", valor);
                cmd.Parameters.AddWithValue("@desc", descricao);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Movimentação registrada!");

            txtValor.Text = "";
            txtDescricao.Text = "";
            cbTipo.SelectedIndex = -1;

            CarregarMovimentacoes();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dgvMov.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione uma movimentação para excluir.");
                return;
            }

            int id = Convert.ToInt32(dgvMov.SelectedRows[0].Cells["id"].Value);

            if (MessageBox.Show("Deseja realmente excluir?",
                "Confirmação", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            using (var con = Conexao.Conectar())
            {
                string sql = "DELETE FROM caixa_movimentacoes WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            CarregarMovimentacoes();
        }
    }
}
