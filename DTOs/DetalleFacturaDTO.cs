using GESFactura.Entities;

namespace GESFactura.DTOs
{
    public class DetalleFacturaDTO
    {
        public double CantidadProducto { get; set; }
        public Producto Producto { get; set; }
        public double TotalProducto { get; set; }
    }
}
