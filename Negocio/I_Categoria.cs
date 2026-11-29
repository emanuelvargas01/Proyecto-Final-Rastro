
using System.Collections.Generic;
using Entidades;

namespace Negocio
{
    public interface I_Categoria
    {
        bool Registrar(E_Categoria categoria);

        List<E_Categoria> Listar();

        bool Actualizar(E_Categoria categoria);

        bool CambiarEstado(int idCategoria, bool estado);

        List<E_Categoria> Buscar(string filtro);
        List<E_Categoria> ListarPorEstado(bool estado);
    }
}
