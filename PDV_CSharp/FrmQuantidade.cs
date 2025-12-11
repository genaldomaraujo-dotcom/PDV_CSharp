using System;
using System.Globalization;
using System.Windows.Forms;

namespace PDV_CSharp
{
    public partial class FrmQuantidade : Form
    {
        // Retornos
        public decimal QuantidadePadronizada => QuantidadeConvertida;   // quantidade já convertida para a unidade ORIGINAL do insumo
        public string UnidadeSelecionada => cmbUnidadeReceita.SelectedItem?.ToString().ToLower() ?? unidadeOriginal;

        public decimal QuantidadeConvertida = 0;    // retorno na unidade ORIGINAL
        public decimal SubtotalCalculado = 0;
        public bool Confirmado = false;

        // Dados originais do insumo
        private string unidadeOriginal = "";
        private decimal custoUnitarioOriginal = 0;

        public FrmQuantidade(string unidadeDoInsumo, decimal custoUnitario)
        {
            InitializeComponent();

            // normaliza para minúsculo
            unidadeOriginal = unidadeDoInsumo.ToLower();
            custoUnitarioOriginal = custoUnitario;

            txtUnidadeOriginal.Text = unidadeOriginal;

            cmbUnidadeReceita.Items.AddRange(new object[]
            {
                "kg", "g", "mg", "l", "ml", "un"
            });

            // Seleciona a mesma unidade do insumo por padrão
            if (cmbUnidadeReceita.Items.Contains(unidadeOriginal))
                cmbUnidadeReceita.SelectedItem = unidadeOriginal;
            else
                cmbUnidadeReceita.SelectedIndex = 0;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(
                    txtQuantidade.Text.Replace(",", "."),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out decimal quantidadeDigitada))
            {
                MessageBox.Show("Informe uma quantidade válida.");
                return;
            }

            if (quantidadeDigitada <= 0)
            {
                MessageBox.Show("A quantidade deve ser maior que zero.");
                return;
            }

            string unidadeReceita = UnidadeSelecionada;

            // converter para unidade ORIGINAL
            decimal quantidadeConvertida = ConverterUnidade(
                quantidadeDigitada,
                unidadeReceita,
                unidadeOriginal
            );

            QuantidadeConvertida = quantidadeConvertida;

            // calcular subtotal
            SubtotalCalculado = quantidadeConvertida * custoUnitarioOriginal;

            Confirmado = true;
            this.DialogResult = DialogResult.OK; // IMPORTANTE!
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Confirmado = false;
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txtQuantidade_TextChanged(object sender, EventArgs e)
        {
            AtualizarPreview();
        }

        private void cmbUnidadeReceita_SelectedIndexChanged(object sender, EventArgs e)
        {
            AtualizarPreview();
        }

        private void AtualizarPreview()
        {
            if (!decimal.TryParse(
                    txtQuantidade.Text.Replace(",", "."),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out decimal qtd))
            {
                lblConversao.Text = "";
                lblSubtotal.Text = "Subtotal: R$ 0,00";
                return;
            }

            string unidadeReceita = UnidadeSelecionada;

            decimal convertido = ConverterUnidade(qtd, unidadeReceita, unidadeOriginal);

            lblConversao.Text =
                $"{qtd} {unidadeReceita} = {convertido:N3} {unidadeOriginal}";

            lblSubtotal.Text =
                $"Subtotal: R$ {(convertido * custoUnitarioOriginal):N2}";
        }

        // ---------------------------------------------------
        // 🔥 SISTEMA DE CONVERSÃO DE UNIDADES
        // ---------------------------------------------------
        private decimal ConverterUnidade(decimal valor, string de, string para)
        {
            de = de.ToLower();
            para = para.ToLower();

            if (de == para)
                return valor;

            // =========================
            // MASSA
            // =========================
            if (de == "kg" && para == "g") return valor * 1000;
            if (de == "kg" && para == "mg") return valor * 1000000;

            if (de == "g" && para == "kg") return valor / 1000;
            if (de == "g" && para == "mg") return valor * 1000;

            if (de == "mg" && para == "g") return valor / 1000;
            if (de == "mg" && para == "kg") return valor / 1000000;

            // =========================
            // VOLUME
            // =========================
            if (de == "l" && para == "ml") return valor * 1000;
            if (de == "ml" && para == "l") return valor / 1000;

            // =========================
            // UNIDADE (unidade = peça)
            // =========================
            if (de == "un" || para == "un")
                return valor; // sem conversão

            // fallback
            return valor;
        }
    }
}
