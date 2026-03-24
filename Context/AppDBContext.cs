using GESFactura.Entities;
using Microsoft.EntityFrameworkCore;

namespace GESFactura.Context
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }

        public DbSet<Factura> Factura { get; set; }
        public DbSet<DetalleFactura> DetFactura { get; set; }
        public DbSet<Producto> Producto { get; set; }

        /*
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Factura>(
                tb => {
                    tb.HasKey(col => col.NumeroDocumento);
                    tb.Property(col => col.NumeroDocumento).UseIdentityColumn();
                    tb.Property(col => col.RUTVendedor);
                    tb.Property(col => col.DvVendedor);
                    tb.Property(col => col.RUTComprador);
                    tb.Property(col => col.DvComprador);
                    tb.Property(col => col.DireccionComprador);
                    tb.Property(col => col.ComunaComprador);
                    tb.Property(col => col.RegionComprador);
                    tb.Property(col => col.TotalFactura);
                });

            modelBuilder.Entity<DetalleFactura>(
                tb => {
                    tb.HasKey(d => d.idDetalle);
                    tb.Property(d => d.CantidadProducto);
                    tb.Property(d => d.ProductoId);
                    tb.Property(d => d.TotalProducto);
                });

            modelBuilder.Entity<Producto>(
                tb =>
                {
                    tb.HasKey(p => p.idProducto);
                    tb.Property(p => p.Descripcion);
                    tb.Property(p => p.Valor);
                });
        }
        */
    }
}
