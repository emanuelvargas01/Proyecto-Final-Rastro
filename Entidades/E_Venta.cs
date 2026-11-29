
using System;

namespace Entidades
{
    public class E_Venta
    {
        public int IdVenta { get; set; }

        public int IdCliente { get; set; }

        public int IdUsuario { get; set; }

        public DateTime FechaVenta { get; set; }

        public decimal Subtotal { get; set; }

        public decimal PorcentajeItbms { get; set; }

        public decimal Itbms { get; set; }

        public decimal Total { get; set; }

        public string Estado { get; set; }

        // Datos adicionales para mostrar en pantalla
        public string NombreCliente { get; set; }

        public string NombreUsuario { get; set; }
    }
}
