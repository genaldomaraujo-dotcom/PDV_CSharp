using MySql.Data.MySqlClient;
using PDV_CSharp.Database;
using System;

namespace PDV_CSharp
{
    public class CaixaMovDAO
    {
        // ================================
        // PEGAR TOTAL DE ENTRADAS
        // ================================
        public static decimal GetEntradas(int idCaixa)
        {
            using (var conn = Conexao.Conectar())
            {
                string sql = @"
                    SELECT IFNULL(SUM(valor), 0)
                    FROM caixa_movimentacoes
                    WHERE id_caixa = @id AND tipo = 'entrada'";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", idCaixa);

                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToDecimal(result) : 0;
            }
        }

        // ================================
        // PEGAR TOTAL DE SAÍDAS
        // ================================
        public static decimal GetSaidas(int idCaixa)
        {
            using (var conn = Conexao.Conectar())
            {
                string sql = @"
                    SELECT IFNULL(SUM(valor), 0)
                    FROM caixa_movimentacoes
                    WHERE id_caixa = @id AND tipo = 'saida'";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", idCaixa);

                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToDecimal(result) : 0;
            }
        }

        // ================================
        // INSERIR MOVIMENTAÇÃO
        // ================================
        public static void Inserir(int idCaixa, string tipo, string descricao, decimal valor)
        {
            using (var conn = Conexao.Conectar())
            {
                string sql = @"
                    INSERT INTO caixa_movimentacoes (id_caixa, tipo, descricao, valor)
                    VALUES (@id, @tipo, @descricao, @valor)";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", idCaixa);
                cmd.Parameters.AddWithValue("@tipo", tipo);
                cmd.Parameters.AddWithValue("@descricao", descricao);
                cmd.Parameters.AddWithValue("@valor", valor);

                cmd.ExecuteNonQuery();
            }
        }
    }
}
