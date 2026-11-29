using System.Collections.Generic;
using Entidades;

namespace Negocio
{
    public interface I_Inventario
    {
        int Registrar(E_Inventario inventario);

        List<E_Inventario> Listar(bool estado);

        List<E_Inventario> ListarTodoParaReporte();

        E_Inventario ObtenerPorId(int idInventario);

        List<E_Inventario> Buscar(string filtro, bool estado);

        bool Actualizar(E_Inventario inventario);

        bool CambiarEstado(
            int idInventario,
            bool estado,
            int idUsuario);
    }
}