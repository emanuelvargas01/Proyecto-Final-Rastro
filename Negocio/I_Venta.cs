using System.Collections.Generic;
using Entidades;

namespace Negocio
{
    public interface I_Venta
    {
        int Registrar(E_Venta venta, List<E_DetalleVenta> detalles);
        List<E_Venta> Listar();
        List<E_DetalleVenta> ListarDetalles(int idVenta);
    }
}