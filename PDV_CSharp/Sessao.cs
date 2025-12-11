using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PDV_CSharp
{
    public static class Sessao
    {
        public static int UsuarioID { get; set; }
        public static string UsuarioNome { get; set; }
        public static string UsuarioNivel { get; set; }

        // Nome usado pelo seu projeto
        public static int IdCaixaAberto { get; set; } = 0;

        public static void EncerrarSessao()
        {
            UsuarioID = 0;
            UsuarioNome = null;
            UsuarioNivel = null;
            IdCaixaAberto = 0;
        }
    }
}


