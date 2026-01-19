using System;

namespace ModaPlusApp.ModeloNegocio
{
    public class CostosDirectos
    {
        public int IdCosto { get; set; }
        public int IdVenta { get; set; }
        public decimal CostoUnitario { get; set; }
        public int Cantidad { get; set; }
        public decimal ImporteCosto { get; set; }

        // ✅ Relación con Venta (no nula, EF la completa)
        public Ventas Venta { get; set; } = null!;
    }
}
