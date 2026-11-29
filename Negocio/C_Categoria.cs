
using System;
using System.Collections.Generic;
using Datos;
using Entidades;

namespace Negocio
{
    public class C_Categoria : I_Categoria
    {
        private readonly D_Categoria datosCategoria =
            new D_Categoria();

        // 1. REGISTRAR
        public bool Registrar(E_Categoria categoria)
        {
            ValidarCategoria(categoria);

            if (datosCategoria.ExisteNombre(categoria.Nombre))
                throw new ArgumentException(
                    "Ya existe una categoría con ese nombre.");

            return datosCategoria.Registrar(categoria);
        }

        // 2. LISTAR
        public List<E_Categoria> Listar()
        {
            return datosCategoria.Listar();
        }

        // 3. ACTUALIZAR
        public bool Actualizar(E_Categoria categoria)
        {
            if (categoria == null)
                throw new ArgumentException(
                    "La categoría no puede estar vacía.");

            if (categoria.IdCategoria <= 0)
                throw new ArgumentException(
                    "El identificador de la categoría no es válido.");

            ValidarCategoria(categoria);

            if (datosCategoria.ExisteNombre(
                categoria.Nombre, categoria.IdCategoria))
            {
                throw new ArgumentException(
                    "Ya existe otra categoría con ese nombre.");
            }

            return datosCategoria.Actualizar(categoria);
        }

        // 4. CAMBIAR ESTADO
        public bool CambiarEstado(int idCategoria, bool estado)
        {
            if (idCategoria <= 0)
                throw new ArgumentException(
                    "El identificador de la categoría no es válido.");

            return datosCategoria.CambiarEstado(idCategoria, estado);
        }

        // 5. BUSCAR
        public List<E_Categoria> Buscar(string filtro)
        {
            if (string.IsNullOrWhiteSpace(filtro))
                return datosCategoria.Listar();

            return datosCategoria.Buscar(filtro.Trim());
        }

        // 6. VALIDACIONES
        private void ValidarCategoria(E_Categoria categoria)
        {
            if (categoria == null)
                throw new ArgumentException(
                    "La categoría no puede estar vacía.");

            if (string.IsNullOrWhiteSpace(categoria.Nombre))
                throw new ArgumentException(
                    "Debe ingresar el nombre de la categoría.");

            if (categoria.Nombre.Trim().Length > 100)
                throw new ArgumentException(
                    "El nombre no puede superar los 100 caracteres.");

            if (categoria.Descripcion != null &&
                categoria.Descripcion.Length > 255)
            {
                throw new ArgumentException(
                    "La descripción no puede superar los 255 caracteres.");
            }

            categoria.Nombre = categoria.Nombre.Trim();

            if (categoria.Descripcion != null)
                categoria.Descripcion = categoria.Descripcion.Trim();
        }
        public List<E_Categoria> ListarPorEstado(bool estado)
        {
            return datosCategoria.ListarPorEstado(estado);
        }
    }
}
