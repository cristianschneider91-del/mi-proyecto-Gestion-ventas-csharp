using System;

namespace ModaPlusApp.ModeloNegocio
{
    public class Ventas
    {
        public int IdVenta { get; set; }
        public DateTime FechaVenta { get; set; }
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal ImporteTotal { get; set; }

        // ✅ Evita el error del compilador (EF completa este valor)
        public Producto Producto { get; set; } = null!;
    }
}


