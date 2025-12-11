using System;
using MySql.Data.MySqlClient;
using PDV_CSharp.Database;

public static class CaixaDAO
{
    // =========================================
    //  ABRIR CAIXA
    // =========================================
    public static int AbrirCaixa(decimal valorAbertura, int idUsuario)
    {
        using (MySqlConnection conn = Conexao.Conectar())
        {
            string sql = @"
                INSERT INTO caixa (DataAbertura, ValorAbertura, Status, IdUsuario)
                VALUES (NOW(), @ValorAbertura, 'ABERTO', @IdUsuario);
                SELECT LAST_INSERT_ID();
            ";

            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ValorAbertura", valorAbertura);
            cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }

    // =========================================
    //  FECHAR CAIXA
    // =========================================
    public static void FecharCaixa(int idCaixa, decimal valorFechamento)
    {
        using (MySqlConnection conn = Conexao.Conectar())
        {
            string sql = @"
                UPDATE caixa
                SET DataFechamento = NOW(),
                    ValorFechamento = @ValorFechamento,
                    Status = 'FECHADO'
                WHERE Id = @Id;
            ";

            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", idCaixa);
            cmd.Parameters.AddWithValue("@ValorFechamento", valorFechamento);

            cmd.ExecuteNonQuery();
        }
    }

    // =========================================
    //  VERIFICAR SE EXISTE CAIXA ABERTO
    // =========================================
    public static bool ExisteCaixaAberto()
    {
        using (MySqlConnection conn = Conexao.Conectar())
        {
            string sql = "SELECT COUNT(*) FROM caixa WHERE Status = 'ABERTO'";

            MySqlCommand cmd = new MySqlCommand(sql, conn);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
    }

    // =========================================
    //  OBTER ID DO CAIXA ABERTO
    // =========================================
    public static int GetCaixaAberto()
    {
        using (MySqlConnection conn = Conexao.Conectar())
        {
            string sql = @"
                SELECT Id 
                FROM caixa 
                WHERE Status = 'ABERTO'
                ORDER BY Id DESC
                LIMIT 1;
            ";

            MySqlCommand cmd = new MySqlCommand(sql, conn);
            object result = cmd.ExecuteScalar();

            return result != null ? Convert.ToInt32(result) : 0;
        }
    }

    // =========================================
    //  OBTER VALOR DE ABERTURA
    // =========================================
    public static decimal GetValorAbertura()
    {
        int idCaixa = GetCaixaAberto();
        if (idCaixa == 0) return 0;

        using (MySqlConnection conn = Conexao.Conectar())
        {
            string sql = "SELECT ValorAbertura FROM caixa WHERE Id = @Id";

            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", idCaixa);

            object result = cmd.ExecuteScalar();
            return result != null ? Convert.ToDecimal(result) : 0;
        }
    }

    // =========================================
    //  REGISTRAR MOVIMENTAÇÃO
    // =========================================
    public static void RegistrarMovimento(int idCaixa, string tipo, decimal valor, string descricao)
    {
        using (MySqlConnection conn = Conexao.Conectar())
        {
            string sql = @"
                INSERT INTO movimentacoescaixa (IdCaixa, Tipo, Valor, Descricao, DataMovimento)
                VALUES (@IdCaixa, @Tipo, @Valor, @Descricao, NOW());
            ";

            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@IdCaixa", idCaixa);
            cmd.Parameters.AddWithValue("@Tipo", tipo);
            cmd.Parameters.AddWithValue("@Valor", valor);
            cmd.Parameters.AddWithValue("@Descricao", descricao ?? "");

            cmd.ExecuteNonQuery();
        }
    }

    // =========================================
    //  TOTAL ENTRADAS
    // =========================================
    public static decimal GetTotalEntradas(int idCaixa)
    {
        using (MySqlConnection conn = Conexao.Conectar())
        {
            string sql = @"
                SELECT SUM(Valor) 
                FROM movimentacoescaixa 
                WHERE IdCaixa = @Id AND Tipo = 'ENTRADA';
            ";

            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", idCaixa);

            object result = cmd.ExecuteScalar();
            return result != null && result != DBNull.Value ? Convert.ToDecimal(result) : 0;
        }
    }

    // =========================================
    //  TOTAL SAÍDAS
    // =========================================
    public static decimal GetTotalSaidas(int idCaixa)
    {
        using (MySqlConnection conn = Conexao.Conectar())
        {
            string sql = @"
                SELECT SUM(Valor)
                FROM movimentacoescaixa 
                WHERE IdCaixa = @Id AND Tipo = 'SAIDA';
            ";

            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", idCaixa);

            object result = cmd.ExecuteScalar();
            return result != null && result != DBNull.Value ? Convert.ToDecimal(result) : 0;
        }
    }

    // =========================================
    //  SALDO
    // =========================================
    public static decimal GetSaldo(int idCaixa)
    {
        return GetValorAbertura()
             + GetTotalEntradas(idCaixa)
             - GetTotalSaidas(idCaixa);
    }

    public static decimal GetValorAbertura(int idCaixa)
    {
        using (MySqlConnection conn = Conexao.Conectar())
        {
            string sql = "SELECT ValorAbertura FROM caixa WHERE Id = @Id";

            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", idCaixa);

            object result = cmd.ExecuteScalar();
            return result != null ? Convert.ToDecimal(result) : 0;
        }
    }


}
