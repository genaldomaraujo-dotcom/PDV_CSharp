using MySql.Data.MySqlClient;
using PDV_CSharp.Database;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PDV_CSharp
{
    public partial class FrmPrincipal : Form
    {
        string usuarioNome;
        string usuarioNivel;
        int usuarioId;
        int idCaixaAtual = 0;

        public FrmPrincipal(int id, string nome, string nivel)
        {
            InitializeComponent();
            usuarioId = id;
            usuarioNome = nome;
            usuarioNivel = nivel;
        }

        private void ConfigureCard(Panel card, Label title, Label value, string titleText, string defaultValue, int top)
        {
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Size = new System.Drawing.Size(240, 110);
            card.Location = new Point(10, top);

            title.Text = titleText;
            title.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            title.Location = new Point(10, 10);
            title.AutoSize = true;

            value.Text = defaultValue;
            value.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            value.ForeColor = Color.DarkBlue;
            value.Location = new Point(10, 50);
            value.AutoSize = true;

            card.Controls.Add(title);
            card.Controls.Add(value);
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            lblUsuario.Text = $"Usuário: {usuarioNome} ({usuarioNivel})";

            // 1. Configura os cards visuais (só uma vez)
            ConfigureCard(this.cardCaixa, this.lblCardCaixaTitle, this.lblCardCaixaValue,
                 "Caixa", "R$ 0,00", 10);

            ConfigureCard(this.cardEntradas, this.lblCardEntradasTitle, this.lblCardEntradasValue,
                "Entradas", "R$ 0,00", 140);

            ConfigureCard(this.cardSaidas, this.lblCardSaidasTitle, this.lblCardSaidasValue,
                 "Saídas", "R$ 0,00", 270);

            ConfigureCard(this.cardVendas, this.lblCardVendasTitle, this.lblCardVendasValue,
                "Vendas do Dia", "R$ 0,00", 400);

            ConfigureCard(this.cardSaldo, this.lblCardSaldoTitle, this.lblCardSaldoValue,
                "Saldo Atual", "R$ 0,00", 530);

            // 2. Restaurar estado do caixa (antes de atualizar painel)
            RestaurarEstadoCaixa();

            // 3. Atualizar dashboard (pega valores do banco se necessário)
            AtualizarDashboard();
        }

        // Restaura o estado do caixa quando o sistema inicia
        private void RestaurarEstadoCaixa()
        {
            idCaixaAtual = BuscarCaixaAberto();

            // garante que Sessao tenha o valor correto para outras telas
            Sessao.IdCaixaAberto = idCaixaAtual;

            if (idCaixaAtual > 0)
            {
                lblCardCaixaValue.Text = "CAIXA ABERTO";
                lblCardCaixaValue.ForeColor = Color.Green;

                abrirCaixaToolStripMenuItem.Enabled = false; // se quiser impedir abrir outro
                vendasToolStripMenuItem1.Enabled = true;     // habilita vendas
                FecharCaixaToolStripMenuItem2.Enabled = true;
            }
            else
            {
                lblCardCaixaValue.Text = "CAIXA FECHADO";
                lblCardCaixaValue.ForeColor = Color.Red;

                abrirCaixaToolStripMenuItem.Enabled = true;
                vendasToolStripMenuItem1.Enabled = false;
                FecharCaixaToolStripMenuItem2.Enabled = false;

                // opcional: ZerarCards();
            }
        }


        private void ZerarCards()
        {
            lblCardVendasValue.Text = "R$ 0,00";
            lblCardEntradasValue.Text = "R$ 0,00";
            lblCardSaidasValue.Text = "R$ 0,00";
            lblCardSaldoValue.Text = "R$ 0,00";
        }

        // Recarrega os totais do caixa atual (usa consultas diretas)
        private void CarregarTotaisDoCaixa(int idCaixa)
        {
            if (idCaixa == 0)
            {
                ZerarCards();
                return;
            }

            try
            {
                using (var con = Conexao.Conectar())
                {
                    // total entradas / saídas por caixa
                    string sqlMov = @"
                        SELECT tipo, IFNULL(SUM(valor),0) AS total
                        FROM caixa_movimentacoes
                        WHERE id_caixa = @id
                        GROUP BY tipo;
                    ";
                    using (var cmd = new MySqlCommand(sqlMov, con))
                    {
                        cmd.Parameters.AddWithValue("@id", idCaixa);
                        using (var da = new MySqlDataAdapter(cmd))
                        {
                            var dt = new DataTable();
                            da.Fill(dt);

                            decimal entradas = 0m, saidas = 0m;
                            foreach (DataRow r in dt.Rows)
                            {
                                string tipo = r["tipo"].ToString();
                                decimal total = Convert.ToDecimal(r["total"]);
                                if (tipo.Equals("entrada", StringComparison.OrdinalIgnoreCase)) entradas = total;
                                else if (tipo.Equals("saida", StringComparison.OrdinalIgnoreCase)) saidas = total;
                            }

                            lblCardEntradasValue.Text = entradas.ToString("C2");
                            lblCardSaidasValue.Text = saidas.ToString("C2");
                        }
                    }

                    // vendas do dia (pode ser adaptado para filtrar por id_caixa se desejar)
                    string sqlVendasHoje = @"SELECT IFNULL(SUM(valor_total),0) FROM vendas WHERE DATE(data_venda) = CURDATE()";
                    using (var cmd = new MySqlCommand(sqlVendasHoje, con))
                    {
                        decimal vendasHoje = Convert.ToDecimal(cmd.ExecuteScalar());
                        lblCardVendasValue.Text = vendasHoje.ToString("C2");
                    }

                    // valor abertura do caixa
                    string sqlAbertura = "SELECT IFNULL(valor_abertura,0) FROM caixa WHERE id = @id";
                    decimal valorAbertura = 0m;
                    using (var cmd = new MySqlCommand(sqlAbertura, con))
                    {
                        cmd.Parameters.AddWithValue("@id", idCaixa);
                        object o = cmd.ExecuteScalar();
                        valorAbertura = o != null && o != DBNull.Value ? Convert.ToDecimal(o) : 0m;
                    }

                    // calcula saldo: abertura + vendas + entradas - saídas
                    decimal entradasVal = ParseCurrencyToDecimal(lblCardEntradasValue.Text);
                    decimal saidasVal = ParseCurrencyToDecimal(lblCardSaidasValue.Text);
                    decimal vendasVal = ParseCurrencyToDecimal(lblCardVendasValue.Text);

                    decimal saldo = valorAbertura + vendasVal + entradasVal - saidasVal;
                    lblCardSaldoValue.Text = saldo.ToString("C2");
                    lblCardSaldoValue.ForeColor = saldo >= 0 ? Color.DarkGreen : Color.DarkRed;

                    // ajusta título de entradas para mostrar abertura
                    lblCardEntradasTitle.Text = $"Entradas (Abertura {valorAbertura.ToString("C2")})";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar totais do caixa: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal ParseCurrencyToDecimal(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0m;
            s = s.Replace("R$", "").Replace("$", "").Replace(" ", "").Trim();
            if (decimal.TryParse(s, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.CurrentCulture, out decimal v))
                return v;
            // tente InvariantCulture (caso esteja com ponto)
            decimal.TryParse(s, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out v);
            return v;
        }

        private void AtualizarDashboard()
        {
            try
            {
                idCaixaAtual = BuscarCaixaAberto();

                if (idCaixaAtual == 0)
                {
                    // sem caixa aberto
                    lblCardCaixaValue.Text = "Fechado";
                    lblCardCaixaValue.ForeColor = Color.DarkRed;
                    ZerarCards();
                    return;
                }

                // há caixa aberto: atualiza valores no painel
                CarregarTotaisDoCaixa(idCaixaAtual);
                lblCardCaixaValue.Text = $"Aberto (#{idCaixaAtual})";
                lblCardCaixaValue.ForeColor = Color.DarkGreen;
                vendasToolStripMenuItem1.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar painel: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int BuscarCaixaAberto()
        {
            try
            {
                using (var con = Conexao.Conectar())
                {
                    string sql = "SELECT id FROM caixa WHERE status = 'aberto' ORDER BY id DESC LIMIT 1";
                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
            }
            catch
            {
                return 0;
            }
        }

        // ---------------------------
        // Handlers de menu (mantive os seus)
        // ---------------------------
        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void produtosToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FrmProdutos tela = new FrmProdutos();
            tela.ShowDialog();
            AtualizarDashboard();
        }

        private void clientesToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FrmClientes tela = new FrmClientes();
            tela.ShowDialog();
            AtualizarDashboard();
        }

        private void vendasToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmVendas tela = new FrmVendas();
            tela.ShowDialog();
            AtualizarDashboard();
        }

        private void abrirCaixaToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FrmCaixa caixa = new FrmCaixa(usuarioId);
            caixa.ShowDialog();

            // atualiza idCaixaAtual e dashboard
            idCaixaAtual = BuscarCaixaAberto();
            AtualizarDashboard();
        }

        private void vendasToolStripMenuItem1_Click_1(object sender, EventArgs e)
        {
            FrmVendas tela = new FrmVendas();
            tela.ShowDialog();
            AtualizarDashboard();
        }

        private void hitoricoToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FrmHistoricoCaixas tela = new FrmHistoricoCaixas();
            tela.ShowDialog();
            AtualizarDashboard();
        }

        private void movimentaçõesToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            idCaixaAtual = BuscarCaixaAberto();

            if (idCaixaAtual == 0)
            {
                MessageBox.Show("Nenhum caixa está aberto!");
                return;
            }

            FrmMovimentacoes mov = new FrmMovimentacoes(idCaixaAtual);
            mov.ShowDialog();
            AtualizarDashboard();
        }

        private void usuáriosToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FrmUsuario usu = new FrmUsuario();
            usu.ShowDialog();
            AtualizarDashboard();
        }

        private void relatorioFinanceiroToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FrmRelatorioFinanceiro f = new FrmRelatorioFinanceiro();
            f.ShowDialog();
            AtualizarDashboard();
        }

        private void fornecedoresToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FrmFornecedores f = new FrmFornecedores();
            f.ShowDialog();
        }

        private void insumosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmInsumos frm = new FrmInsumos();
            frm.ShowDialog();
        }

        private void vendasToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            FrmRelatorioVendas frm = new FrmRelatorioVendas();
            frm.ShowDialog();
        }

        private void vendasPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmRelVendasCliente frm = new FrmRelVendasCliente();
            frm.ShowDialog();
        }

        private void criarReceitaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmReceitas frm = new FrmReceitas();
            frm.ShowDialog();
        }

        private void FecharCaixaToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            FrmCaixa caixa = new FrmCaixa(usuarioId);
            caixa.ShowDialog();

            // atualiza idCaixaAtual e dashboard
            idCaixaAtual = BuscarCaixaAberto();
            AtualizarDashboard();

        }
    }
}
