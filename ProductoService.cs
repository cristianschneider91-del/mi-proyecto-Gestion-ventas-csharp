using System.Collections.Generic;
using System.Linq;
using ModaPlusApp.ModeloNegocio;
using ModaPlusApp.Persistencia;

namespace ModaPlusApp.Services
{
    public class ProductoService
    {
        private readonly AplicacionDbContext _context;

        public ProductoService()
        {
            _context = new AplicacionDbContext();
        }

        public List<Producto> ObtenerTodos()
        {
            return _context.Productos
                .OrderBy(p => p.Nombre)
                .ToList();
        }

        public void Agregar(Producto producto)
        {
            _context.Productos.Add(producto);
            _context.SaveChanges();
        }

        public void Eliminar(Producto producto)
        {
            _context.Productos.Remove(producto);
            _context.SaveChanges();
        }
    }
}

