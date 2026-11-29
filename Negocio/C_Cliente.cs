
using Datos;
using Entidades;
using System;
using System.Collections.Generic;

namespace Negocio
{
    public class C_Cliente : I_Cliente
    {
        private readonly D_Cliente datosCliente = new D_Cliente();

        // 1. REGISTRAR
        public bool Registrar(E_Cliente cliente)
        {
            if (cliente == null)
                throw new ArgumentException("El cliente no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(cliente.NombreCompleto))
                throw new ArgumentException("Debe ingresar el nombre del cliente.");

            if (string.IsNullOrWhiteSpace(cliente.Cedula))
                throw new ArgumentException("Debe ingresar la cédula.");

            if (string.IsNullOrWhiteSpace(cliente.Telefono))
                throw new ArgumentException("Debe ingresar el teléfono.");

            return datosCliente.Registrar(cliente);
        }

        // 2. LISTAR
        public List<E_Cliente> Listar()
        {
            return datosCliente.Listar();
        }

        // 3. ACTUALIZAR
        public bool Actualizar(E_Cliente cliente)
        {
            if (cliente == null)
                throw new ArgumentException("El cliente no puede estar vacío.");

            if (cliente.IdCliente <= 0)
                throw new ArgumentException("El identificador del cliente no es válido.");

            if (string.IsNullOrWhiteSpace(cliente.NombreCompleto))
                throw new ArgumentException("Debe ingresar el nombre del cliente.");

            if (string.IsNullOrWhiteSpace(cliente.Cedula))
                throw new ArgumentException("Debe ingresar la cédula.");

            if (string.IsNullOrWhiteSpace(cliente.Telefono))
                throw new ArgumentException("Debe ingresar el teléfono.");

            return datosCliente.Actualizar(cliente);
        }

        // 4. DESACTIVAR
        public bool Desactivar(int idCliente)
        {
            if (idCliente <= 0)
                throw new ArgumentException("El identificador del cliente no es válido.");

            return datosCliente.Desactivar(idCliente);
        }
        // 5. BUSCAR CLIENTES
        public List<E_Cliente> Buscar(string filtro)
        {
            if (string.IsNullOrWhiteSpace(filtro))
                return datosCliente.Listar();

            return datosCliente.Buscar(filtro.Trim());
        }
    }
}
