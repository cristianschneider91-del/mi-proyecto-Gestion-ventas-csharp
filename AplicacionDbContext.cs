using Microsoft.EntityFrameworkCore;
using ModaPlusApp.ModeloNegocio;

namespace ModaPlusApp.Persistencia
{
    public class AplicacionDbContext : DbContext
    {
        // ===============================
        // Tablas del modelo
        // ===============================
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Ventas> Ventas { get; set; }
        public DbSet<CostosDirectos> CostoDirecto { get; set; }   // ✅ singular
        public DbSet<GastosOperativos> GastosOperativos { get; set; }
        public DbSet<EstadoResultados> EstadosResultados { get; set; }

        // ===============================
        // Conexión
        // ===============================
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=LENOVO10\SQLEXPRESS;Database=ModaPlusDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        // ===============================
        // Mapeo de entidades
        // ===============================
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ---------- PRODUCTO ----------
            modelBuilder.Entity<Producto>().ToTable("Producto");
            modelBuilder.Entity<Producto>().HasKey(p => p.IdProducto);
            modelBuilder.Entity<Producto>().Property(p => p.Codigo).HasColumnName("Codigo");
            modelBuilder.Entity<Producto>().Property(p => p.Nombre).HasColumnName("Nombre");
            modelBuilder.Entity<Producto>().Property(p => p.PrecioVenta).HasColumnName("PrecioVenta");
            modelBuilder.Entity<Producto>().Property(p => p.CostoUnitario).HasColumnName("CostoUnitario");
            modelBuilder.Entity<Producto>().Property(p => p.Stock).HasColumnName("Stock");

            // ---------- VENTA ----------
            modelBuilder.Entity<Ventas>().ToTable("Venta");
            modelBuilder.Entity<Ventas>().HasKey(v => v.IdVenta);
            modelBuilder.Entity<Ventas>().Property(v => v.IdProducto).HasColumnName("IdProducto");
            modelBuilder.Entity<Ventas>().Property(v => v.Cantidad).HasColumnName("Cantidad");
            modelBuilder.Entity<Ventas>().Property(v => v.PrecioUnitario).HasColumnName("PrecioUnitario");
            modelBuilder.Entity<Ventas>().Property(v => v.ImporteTotal).HasColumnName("ImporteTotal").ValueGeneratedOnAddOrUpdate();
            modelBuilder.Entity<Ventas>().Property(v => v.FechaVenta).HasColumnName("FechaVenta");

            modelBuilder.Entity<Ventas>()
                .HasOne(v => v.Producto)
                .WithMany()
                .HasForeignKey(v => v.IdProducto)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- COSTO DIRECTO ----------
            modelBuilder.Entity<CostosDirectos>().ToTable("CostoDirecto");
            modelBuilder.Entity<CostosDirectos>().HasKey(c => c.IdCosto);
            modelBuilder.Entity<CostosDirectos>().Property(c => c.IdVenta).HasColumnName("IdVenta");
            modelBuilder.Entity<CostosDirectos>().Property(c => c.CostoUnitario).HasColumnName("CostoUnitario");
            modelBuilder.Entity<CostosDirectos>().Property(c => c.Cantidad).HasColumnName("Cantidad");
            modelBuilder.Entity<CostosDirectos>().Property(c => c.ImporteCosto).HasColumnName("ImporteCosto").ValueGeneratedOnAddOrUpdate();

            modelBuilder.Entity<CostosDirectos>()
                .HasOne(c => c.Venta)
                .WithMany()
                .HasForeignKey(c => c.IdVenta)
                .OnDelete(DeleteBehavior.Cascade); // ✅ coincidente con tu ALTER TABLE

            // ---------- GASTO OPERATIVO ----------
            modelBuilder.Entity<GastosOperativos>().ToTable("GastoOperativo");
            modelBuilder.Entity<GastosOperativos>().HasKey(g => g.IdGasto);
            modelBuilder.Entity<GastosOperativos>().Property(g => g.Fecha).HasColumnName("Fecha");
            modelBuilder.Entity<GastosOperativos>().Property(g => g.TipoGasto).HasColumnName("TipoGasto");
            modelBuilder.Entity<GastosOperativos>().Property(g => g.Descripcion).HasColumnName("Descripcion");
            modelBuilder.Entity<GastosOperativos>().Property(g => g.Importe).HasColumnName("Importe");

            // ---------- ESTADO RESULTADOS ----------
            modelBuilder.Entity<EstadoResultados>().ToTable("EstadoResultados");
            modelBuilder.Entity<EstadoResultados>().HasKey(e => e.IdEstado);
            modelBuilder.Entity<EstadoResultados>().Property(e => e.FechaElaboracion).HasColumnName("FechaElaboracion");
            modelBuilder.Entity<EstadoResultados>().Property(e => e.VentasNetas).HasColumnName("VentasNetas");
            modelBuilder.Entity<EstadoResultados>().Property(e => e.CostosDirectos).HasColumnName("CostosDirectos");
            modelBuilder.Entity<EstadoResultados>().Property(e => e.GastosOperativos).HasColumnName("GastosOperativos");
            modelBuilder.Entity<EstadoResultados>().Property(e => e.UtilidadBruta).HasColumnName("UtilidadBruta");
            modelBuilder.Entity<EstadoResultados>().Property(e => e.UtilidadNeta).HasColumnName("UtilidadNeta");
        }
    }
}
