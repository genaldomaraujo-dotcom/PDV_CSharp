using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using PDV_CSharp.Database;

namespace PDV_CSharp
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();

            // Pressionar ENTER faz login
            this.AcceptButton = btnEntrar;
        }

        private void btnEntrar_Click_1(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string senha = txtSenha.Text.Trim();

            if (usuario == "" || senha == "")
            {
                MessageBox.Show("Informe usuário e senha!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var con = Conexao.Conectar())
                {
                    string sql = "SELECT * FROM usuarios WHERE login = @login AND senha = @senha";

                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@login", usuario);
                    cmd.Parameters.AddWithValue("@senha", senha); // futuramente trocaremos por HASH

                    MySqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        int idUsuario = Convert.ToInt32(dr["id"]);
                        string nome = dr["nome"].ToString();
                        string nivel = dr["nivel"].ToString();

                        FrmPrincipal tela = new FrmPrincipal(idUsuario, nome, nivel);
                        tela.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Usuário ou senha incorretos!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao conectar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMostrarSenha_CheckedChanged(object sender, EventArgs e)
        {
            txtSenha.UseSystemPasswordChar = !btnMostrarSenha.Checked;
        }

        private void btnSair_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
