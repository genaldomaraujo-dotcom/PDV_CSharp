using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace PDV_CSharp.Database
{
    public class VendaDAO
    {
        // 🔹 Retorna total vendido no dia atual
        public decimal ObterTotalVendidoHoje()
        {
            decimal total = 0;

            using (var conn = Conexao.Conectar())
            {
                string sql = @"
                    SELECT SUM(valor_total) 
                    FROM vendas 
                    WHERE DATE(data_venda) = CURDATE()
                ";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    var result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                        total = Convert.ToDecimal(result);
                }
            }

            return total;
        }

        // 🔹 Retorna total vendido no caixa atual (por id)
        public decimal ObterTotalVendidoNoCaixa(int idCaixa)
        {
            decimal total = 0;

            using (var conn = Conexao.Conectar())
            {
                string sql = @"
                    SELECT SUM(valor_total)
                    FROM vendas
                    WHERE id_caixa = @id
                ";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", idCaixa);

                    var result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                        total = Convert.ToDecimal(result);
                }
            }

            return total;
        }

        // 🔹 Registrar uma nova venda (caso você use futuramente)
        public int InserirVenda(int idCliente, int idUsuario, int idCaixa, decimal valorTotal)
        {
            using (var conn = Conexao.Conectar())
            {
                string sql = @"
                    INSERT INTO vendas (id_cliente, id_usuario, id_caixa, valor_total)
                    VALUES (@cliente, @usuario, @caixa, @valor);
                    SELECT LAST_INSERT_ID();
                ";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@cliente", idCliente == 0 ? (object)DBNull.Value : idCliente);
                    cmd.Parameters.AddWithValue("@usuario", idUsuario);
                    cmd.Parameters.AddWithValue("@caixa", idCaixa);
                    cmd.Parameters.AddWithValue("@valor", valorTotal);

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }
    }
}
