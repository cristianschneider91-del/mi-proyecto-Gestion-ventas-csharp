using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModaPlusApp.ModeloNegocio
{
    public class EstadoResultados
    {
        public int IdEstado { get; set; }
        public DateTime FechaElaboracion { get; set; }

        public decimal VentasNetas { get; set; }
        public decimal CostosDirectos { get; set; }
        public decimal GastosOperativos { get; set; }

        public decimal UtilidadBruta { get; set; }
        public decimal UtilidadNeta { get; set; }
    }
}
