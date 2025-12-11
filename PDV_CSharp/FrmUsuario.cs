using MySql.Data.MySqlClient;
using PDV_CSharp.Database;
using System;
using System.Data;
using System.Windows.Forms;

namespace PDV_CSharp
{
    public partial class FrmUsuario : Form
    {
        int idSelecionado = 0;

        public FrmUsuario()
        {
            InitializeComponent();
        }

        private void FrmUsuario_Load(object sender, EventArgs e)
        {
            CarregarUsuarios();
            cmbNivel.SelectedIndex = 0;
        }

        private void CarregarUsuarios()
        {
            try
            {
                using (var con = Conexao.Conectar())
                {
                    string sql = "SELECT id, nome, login, nivel FROM usuarios ORDER BY nome";
                    MySqlDataAdapter da = new MySqlDataAdapter(sql, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvUsuarios.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar usuários: " + ex.Message);
            }
        }

        private void LimparCampos()
        {
            idSelecionado = 0;
            txtNome.Text = "";
            txtLogin.Text = "";
            txtSenha.Text = "";
            cmbNivel.SelectedIndex = 0;
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.Trim();
            string login = txtLogin.Text.Trim();
            string senha = txtSenha.Text.Trim();
            string nivel = cmbNivel.Text;

            if (nome == "" || login == "" || (idSelecionado == 0 && senha == ""))
            {
                MessageBox.Show("Preencha todos os campos obrigatórios.");
                return;
            }

            try
            {
                using (var con = Conexao.Conectar())
                {
                    // Verificar login duplicado
                    string sqlCheck = "SELECT id FROM usuarios WHERE login=@login AND id<>@id";
                    MySqlCommand check = new MySqlCommand(sqlCheck, con);
                    check.Parameters.AddWithValue("@login", login);
                    check.Parameters.AddWithValue("@id", idSelecionado);
                    var result = check.ExecuteScalar();

                    if (result != null)
                    {
                        MessageBox.Show("Esse login já está em uso!");
                        return;
                    }

                    string sql;

                    if (idSelecionado == 0)
                    {
                        sql = "INSERT INTO usuarios (nome, login, senha, nivel) VALUES (@nome, @login, @senha, @nivel)";
                    }
                    else
                    {
                        if (senha == "")
                        {
                            sql = "UPDATE usuarios SET nome=@nome, login=@login, nivel=@nivel WHERE id=@id";
                        }
                        else
                        {
                            sql = "UPDATE usuarios SET nome=@nome, login=@login, senha=@senha, nivel=@nivel WHERE id=@id";
                        }
                    }

                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@nome", nome);
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@nivel", nivel);
                    cmd.Parameters.AddWithValue("@senha", senha);
                    cmd.Parameters.AddWithValue("@id", idSelecionado);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Usuário salvo com sucesso!");

                    LimparCampos();
                    CarregarUsuarios();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message);
            }
        }

        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idSelecionado = Convert.ToInt32(dgvUsuarios.Rows[e.RowIndex].Cells["id"].Value);
                txtNome.Text = dgvUsuarios.Rows[e.RowIndex].Cells["nome"].Value.ToString();
                txtLogin.Text = dgvUsuarios.Rows[e.RowIndex].Cells["login"].Value.ToString();
                cmbNivel.Text = dgvUsuarios.Rows[e.RowIndex].Cells["nivel"].Value.ToString();
                txtSenha.Text = ""; // senha nunca deve ser exibida
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0)
            {
                MessageBox.Show("Selecione um usuário.");
                return;
            }

            if (MessageBox.Show("Excluir este usuário?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                using (var con = Conexao.Conectar())
                {
                    string sql = "DELETE FROM usuarios WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@id", idSelecionado);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Usuário excluído!");

                    LimparCampos();
                    CarregarUsuarios();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao excluir: " + ex.Message);
            }
        }
    }
}
