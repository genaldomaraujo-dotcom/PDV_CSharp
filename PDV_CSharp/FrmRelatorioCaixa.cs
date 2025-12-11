using iTextSharp.text.pdf;
using MySql.Data.MySqlClient;
using PDV_CSharp.Database;
using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;

namespace PDV_CSharp
{
    public partial class FrmRelatorioCaixa : Form
    {
        private int idCaixa;

        public FrmRelatorioCaixa(int idCaixa)
        {
            InitializeComponent();
            this.idCaixa = idCaixa;

            CarregarRelatorio();
        }

        private void CarregarRelatorio()
        {
            using (var con = Conexao.Conectar())
            {
                // =======================
                // 1. Buscar dados do caixa
                // =======================
                string sqlCaixa = @"
                    SELECT c.*, u.nome AS usuario
                    FROM caixa c
                    LEFT JOIN usuarios u ON u.id = c.id_usuario
                    WHERE c.id = @id";

                MySqlCommand cmdCaixa = new MySqlCommand(sqlCaixa, con);
                cmdCaixa.Parameters.AddWithValue("@id", idCaixa);

                MySqlDataReader dr = cmdCaixa.ExecuteReader();

                if (!dr.Read())
                {
                    MessageBox.Show("Caixa não encontrado!");
                    //this.Close();
                    return;
                }

                DateTime abertura = dr.GetDateTime("data_abertura");
                DateTime fechamento = dr.IsDBNull(dr.GetOrdinal("data_fechamento"))
                  ? DateTime.Now
                  : dr.GetDateTime("data_fechamento");

                decimal valorAbertura = dr.GetDecimal("valor_abertura");
                decimal valorFechamento = dr.IsDBNull(dr.GetOrdinal("valor_fechamento"))
                   ? 0
                   : dr.GetDecimal("valor_fechamento");

                string usuario = dr.GetString("usuario");

                dr.Close();

                // Mostrar nos labels
                lblCaixa.Text = $"Caixa Nº {idCaixa}";
                lblUsuario.Text = $"Usuário: {usuario}";
                lblAbertura.Text = $"Abertura: {abertura:dd/MM/yyyy HH:mm}";
                lblFechamento.Text = $"Fechamento: {fechamento:dd/MM/yyyy HH:mm}";
                lblValorAbertura.Text = $"Valor Abertura: R$ {valorAbertura:N2}";
                lblValorInformado.Text = $"Valor Informado no Fechamento: R$ {valorFechamento:N2}";

                // =======================
                // 2. Total de vendas
                // =======================
                string sqlVendas = @"
                    SELECT IFNULL(SUM(valor_total), 0)
                    FROM vendas
                    WHERE data_venda BETWEEN @ini AND @fim";

                MySqlCommand cmdVendas = new MySqlCommand(sqlVendas, con);
                cmdVendas.Parameters.AddWithValue("@ini", abertura);
                cmdVendas.Parameters.AddWithValue("@fim", fechamento);

                decimal totalVendas = Convert.ToDecimal(cmdVendas.ExecuteScalar());
                lblTotalVendas.Text = $"Total em Vendas: R$ {totalVendas:N2}";

                // =======================
                // 3. Entradas
                // =======================
                string sqlEntradas = @"
                    SELECT IFNULL(SUM(valor), 0)
                    FROM caixa_movimentacoes
                    WHERE id_caixa = @id AND tipo = 'entrada'";

                MySqlCommand cmdEntradas = new MySqlCommand(sqlEntradas, con);
                cmdEntradas.Parameters.AddWithValue("@id", idCaixa);

                decimal totalEntradas = Convert.ToDecimal(cmdEntradas.ExecuteScalar());
                lblTotalEntradas.Text = $"Entradas: R$ {totalEntradas:N2}";

                // =======================
                // 4. Saídas (Sangria)
                // =======================
                string sqlSaidas = @"
                    SELECT IFNULL(SUM(valor), 0)
                    FROM caixa_movimentacoes
                    WHERE id_caixa = @id AND tipo = 'saida'";

                MySqlCommand cmdSaidas = new MySqlCommand(sqlSaidas, con);
                cmdSaidas.Parameters.AddWithValue("@id", idCaixa);

                decimal totalSaidas = Convert.ToDecimal(cmdSaidas.ExecuteScalar());
                lblTotalSaidas.Text = $"Saídas: R$ {totalSaidas:N2}";

                // =======================
                // 5. Saldo final calculado
                // =======================
                decimal saldoFinal = valorAbertura + totalVendas + totalEntradas - totalSaidas;
                lblSaldoFinal.Text = $"Saldo Calculado: R$ {saldoFinal:N2}";

                // =======================
                // 6. Diferença
                // =======================
                decimal diferenca = valorFechamento - saldoFinal;
                lblDiferenca.Text = $"Diferença: R$ {diferenca:N2}";

                if (diferenca != 0)
                {
                    lblDiferenca.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    lblDiferenca.ForeColor = System.Drawing.Color.Green;
                }
            }
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += Pd_PrintPage;

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = pd;

            preview.ShowDialog();
        }
        private void Pd_PrintPage(object sender, PrintPageEventArgs e)
        {
            int y = 50;
            Font font = new Font("Arial", 12);

            e.Graphics.DrawString("RELATÓRIO DE FECHAMENTO DO CAIXA", new Font("Arial", 14, FontStyle.Bold), Brushes.Black, 50, y);
            y += 40;

            e.Graphics.DrawString(lblAbertura.Text, font, Brushes.Black, 50, y); y += 30;
            e.Graphics.DrawString(lblFechamento.Text, font, Brushes.Black, 50, y); y += 30;
            e.Graphics.DrawString(lblValorAbertura.Text, font, Brushes.Black, 50, y); y += 30;
            e.Graphics.DrawString(lblValorInformado.Text, font, Brushes.Black, 50, y); y += 30;
            e.Graphics.DrawString(lblTotalVendas.Text, font, Brushes.Black, 50, y); y += 30;
            e.Graphics.DrawString(lblUsuario.Text, font, Brushes.Black, 50, y); y += 30;
        }

        private void btnPdf_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Arquivo PDF (*.pdf)|*.pdf";
            sfd.FileName = "Relatorio_Caixa.pdf";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (FileStream stream = new FileStream(sfd.FileName, FileMode.Create))
                {
                    iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document();
                    PdfWriter.GetInstance(pdfDoc, stream);

                    pdfDoc.Open();

                    pdfDoc.Add(new iTextSharp.text.Paragraph("RELATÓRIO DE FECHAMENTO DO CAIXA"));
                    pdfDoc.Add(new iTextSharp.text.Paragraph(" "));
                    pdfDoc.Add(new iTextSharp.text.Paragraph(lblAbertura.Text));
                    pdfDoc.Add(new iTextSharp.text.Paragraph(lblFechamento.Text));
                    pdfDoc.Add(new iTextSharp.text.Paragraph(lblValorAbertura.Text));
                    pdfDoc.Add(new iTextSharp.text.Paragraph(lblValorInformado.Text));
                    pdfDoc.Add(new iTextSharp.text.Paragraph(lblTotalVendas.Text));
                    pdfDoc.Add(new iTextSharp.text.Paragraph(lblUsuario.Text));

                    pdfDoc.Close();
                    stream.Close();
                }

                MessageBox.Show("PDF gerado com sucesso!");
            }
        }

       
    }
}
