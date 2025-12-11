using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace PDV_CSharp.Database
{
    public class Conexao
    {
        private static string servidor = "localhost";
        private static string banco = "pdv_sistema";
        private static string usuario = "root";
        private static string senha = "Gc@06132509";
        private static string strCon = $"SERVER={servidor}; DATABASE={banco}; UID={usuario}; PWD={senha};";

        public static MySqlConnection Conectar()
        {
            var conexao = new MySqlConnection(strCon);
            conexao.Open();
            return conexao;
        }
    }
}
