using System;

namespace ModaPlusApp.ModeloNegocio
{
    public class GastosOperativos
    {
        public int IdGasto { get; set; }
        public DateTime Fecha { get; set; }
        public string? TipoGasto { get; set; }
        public string? Descripcion { get; set; }
        public decimal Importe { get; set; }
    }
}
