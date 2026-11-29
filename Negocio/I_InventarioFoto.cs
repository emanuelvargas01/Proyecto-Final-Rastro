
using System.Collections.Generic;
using Entidades;

namespace Negocio
{
    public interface I_InventarioFoto
    {
        int Registrar(E_InventarioFoto foto);

        List<E_InventarioFoto> ListarPorInventario(int idInventario);

        bool CambiarPrincipal(int idFoto, int idInventario);

        bool Eliminar(int idFoto, int idInventario);
    }
}
