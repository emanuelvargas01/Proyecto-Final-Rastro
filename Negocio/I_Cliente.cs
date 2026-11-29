
using Entidades;
using System.Collections.Generic;

namespace Negocio
{
    public interface I_Cliente
    {
        bool Registrar(E_Cliente cliente);
        List<E_Cliente> Listar();
        bool Actualizar(E_Cliente cliente);
        bool Desactivar(int idCliente);
        List<E_Cliente> Buscar(string filtro);

    }
}
