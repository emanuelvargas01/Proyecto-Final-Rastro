
namespace Entidades
{
    public class E_DetalleVenta
    {
        public int IdDetalle { get; set; }

        public int IdVenta { get; set; }

        public int IdInventario { get; set; }

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        public decimal SubtotalLinea { get; set; }

        // Datos adicionales del inventario
        public string NombreProducto { get; set; }
    }
}
