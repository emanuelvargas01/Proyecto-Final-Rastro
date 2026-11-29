
using System;

namespace Entidades
{
    public class E_Inventario
    {
        public int IdInventario { get; set; }

        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public int IdCategoria { get; set; }

        // Información del vehículo al que pertenece la pieza
        public string MarcaVehiculo { get; set; }

        public string ModeloVehiculo { get; set; }

        public int AnioVehiculo { get; set; }

        // Información comercial
        public decimal Precio { get; set; }

        public int Cantidad { get; set; }

        public bool Estado { get; set; }

        // Trazabilidad
        public int UsuarioCreador { get; set; }

        public int? UsuarioModificador { get; set; }

        public DateTime FechaCreacion { get; set; }

        public DateTime? FechaModificacion { get; set; }

        // Información complementaria para mostrar en la interfaz
        public string NombreCategoria { get; set; }

        public string NombreUsuarioCreador { get; set; }

        public string NombreUsuarioModificador { get; set; }

        public string RutaFotoPrincipal { get; set; }
        public string FirmaDigital { get; set; }
    }
}
