
using System;

namespace Entidades
{
    public class E_InventarioFoto
    {
        public int IdFoto { get; set; }

        public int IdInventario { get; set; }

        public string RutaArchivo { get; set; }

        public string NombreArchivo { get; set; }

        public bool EsPrincipal { get; set; }

        public DateTime FechaCreacion { get; set; }
    }
}
