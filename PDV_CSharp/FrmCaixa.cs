using MySql.Data.MySqlClient;
using PDV_CSharp.Database;
using System;
using System.Data;
using System.Windows.Forms;

namespace PDV_CSharp
{
    public partial class FrmCaixa : Form
    {
        int idUsuario, idCaixaAtual = 0;
        public int CaixaAbertoID => idCaixaAtual;

        public FrmCaixa(int usuario)
        {
            InitializeComponent();
            idUsuario = usuario;
            CarregarCaixa();
        }

        private void CarregarCaixa()
        {
            using (var con = Conexao.Conectar())
            {
                string sql = "SELECT * FROM caixa WHERE status = 'aberto' ORDER BY id DESC LIMIT 1";
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            idCaixaAtual = Convert.ToInt32(dr["id"]);
                            Sessao.IdCaixaAberto = idCaixaAtual;
                            lblStatus.Text = "        Caixa Aberto";
                            lblStatus.ForeColor = System.Drawing.Color.LightGreen;
                            btnAbrirCaixa.Enabled = false;
                            btnFecharCaixa.Enabled = true;
                        }
                        else
                        {
                            idCaixaAtual = 0;
                            Sessao.IdCaixaAberto = 0;
                            lblStatus.Text = " Nenhum caixa aberto";
                            lblStatus.ForeColor = System.Drawing.Color.White;
                            btnAbrirCaixa.Enabled = true;
                            btnFecharCaixa.Enabled = false;
                        }
                    }
                }
            }

            CarregarMovimentacoes();
        }

        private void CarregarMovimentacoes()
        {
            if (idCaixaAtual == 0)
            {
                dgvMov.DataSource = null;
                return;
            }

            using (var con = Conexao.Conectar())
            {
                string sql = "SELECT tipo, descricao, valor, data_mov FROM caixa_movimentacoes WHERE id_caixa = @id";
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", idCaixaAtual);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvMov.DataSource = dt;
                }
            }
        }

        private void btnAbrirCaixa_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtValorAbertura.Text, out decimal valor) || valor < 0)
            {
                MessageBox.Show("Informe um valor válido!");
                return;
            }

            using (var con = Conexao.Conectar())
            {
                // Insere e recupera o ID gerado imediatamente
                string sql = "INSERT INTO caixa (data_abertura, valor_abertura, id_usuario, status) VALUES (NOW(), @valor, @user, 'aberto')";
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@valor", valor);
                    cmd.Parameters.AddWithValue("@user", idUsuario);
                    cmd.ExecuteNonQuery();
                }

                // recuperar last_insert_id()
                using (MySqlCommand cmd2 = new MySqlCommand("SELECT LAST_INSERT_ID()", con))
                {
                    object o = cmd2.ExecuteScalar();
                    if (o != null && int.TryParse(o.ToString(), out int novoId))
                    {
                        idCaixaAtual = novoId;
                        Sessao.IdCaixaAberto = novoId;
                        lblStatus.Text = "        Caixa Aberto";
                        lblStatus.ForeColor = System.Drawing.Color.LightGreen;
                        btnAbrirCaixa.Enabled = false;
                        btnFecharCaixa.Enabled = true;
                    }
                }
            }

            CarregarMovimentacoes();
            MessageBox.Show("Caixa aberto com sucesso!");
        }

        private void btnFecharCaixa_Click(object sender, EventArgs e)
        {
            if (idCaixaAtual == 0) return;

            // Pergunta o valor contado pelo operador
            string input = Microsoft.VisualBasic.Interaction.InputBox(
                "Informe o valor contado no fechamento:",
                "Fechamento do Caixa",
                "0"
            );

            if (!decimal.TryParse(input, out decimal valorFechamentoInformado))
            {
                MessageBox.Show("Valor inválido!");
                return;
            }

            using (var con = Conexao.Conectar())
            {
                string sql = @"UPDATE caixa 
                       SET status = 'fechado', 
                           data_fechamento = NOW(),
                           valor_fechamento = @valor
                       WHERE id = @id";
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", idCaixaAtual);
                    cmd.Parameters.AddWithValue("@valor", valorFechamentoInformado);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Caixa fechado!");

            int caixaFechadoID = idCaixaAtual; // <- salva ID antes de zerar
            idCaixaAtual = 0;
            Sessao.IdCaixaAberto = 0;

            CarregarCaixa();

            // abre relatório com o ID correto do caixa fechado
            FrmRelatorioCaixa rel = new FrmRelatorioCaixa(caixaFechadoID);
            rel.ShowDialog();
        }

        private void RegistrarMov(string tipo)
        {
            if (idCaixaAtual == 0)
            {
                MessageBox.Show("Abra o caixa primeiro!");
                return;
            }

            FrmMovimento mov = new FrmMovimento(tipo, idCaixaAtual);
            mov.ShowDialog();
            CarregarMovimentacoes();
        }

        private void btnEntrada_Click(object sender, EventArgs e)
        {
            RegistrarMov("entrada");
        }

        private void btnSangria_Click(object sender, EventArgs e)
        {
            if (idCaixaAtual == 0)
            {
                MessageBox.Show("Abra o caixa primeiro!");
                return;
            }

            FrmSangria sangria = new FrmSangria(idCaixaAtual);
            sangria.ShowDialog();
            CarregarMovimentacoes();
        }

        private void btnSaida_Click(object sender, EventArgs e)
        {
            RegistrarMov("saida");
        }
    }
}
