using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PDV_CSharp
{
    public class CaixaModel
    {
        public int Id { get; set; }
        public DateTime DataAbertura { get; set; }
        public decimal ValorAbertura { get; set; }
        public DateTime? DataFechamento { get; set; }
        public decimal? ValorFechamento { get; set; }
        public string Status { get; set; }   // "aberto" ou "fechado"
        public int IdUsuario { get; set; }
    }


}
