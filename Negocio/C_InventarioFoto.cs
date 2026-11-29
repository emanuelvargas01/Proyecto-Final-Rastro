
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Entidades;
using Datos;

namespace Negocio
{
    public class C_InventarioFoto : I_InventarioFoto
    {
        private readonly D_InventarioFoto datosFoto =
            new D_InventarioFoto();

        private readonly D_Inventario datosInventario =
            new D_Inventario();

        // =====================================================
        // VALIDAR LOS DATOS DE LA FOTOGRAFÍA
        // =====================================================
        private void ValidarFoto(E_InventarioFoto foto)
        {
            if (foto == null)
                throw new ArgumentException(
                    "No se recibieron los datos de la fotografía.");

            if (foto.IdInventario <= 0)
                throw new ArgumentException(
                    "El identificador del inventario no es válido.");

            if (datosInventario.ObtenerPorId(foto.IdInventario) == null)
                throw new ArgumentException(
                    "La pieza seleccionada no existe.");

            if (string.IsNullOrWhiteSpace(foto.RutaArchivo))
                throw new ArgumentException(
                    "La ruta de la fotografía es obligatoria.");

            if (foto.RutaArchivo.Length > 500)
                throw new ArgumentException(
                    "La ruta de la fotografía es demasiado larga.");

            if (string.IsNullOrWhiteSpace(foto.NombreArchivo))
                throw new ArgumentException(
                    "El nombre del archivo es obligatorio.");

            if (foto.NombreArchivo.Length > 255)
                throw new ArgumentException(
                    "El nombre del archivo es demasiado largo.");

            string extension =
                Path.GetExtension(foto.NombreArchivo).ToLowerInvariant();

            string[] extensionesPermitidas =
            {
                ".jpg",
                ".jpeg",
                ".png",
                ".webp"
            };

            if (!extensionesPermitidas.Contains(extension))
                throw new ArgumentException(
                    "Formato de imagen no permitido. Utilice JPG, PNG o WEBP.");
        }

        // =====================================================
        // REGISTRAR FOTOGRAFÍA
        // =====================================================
        public int Registrar(E_InventarioFoto foto)
        {
            ValidarFoto(foto);

            List<E_InventarioFoto> fotos =
                datosFoto.ListarPorInventario(foto.IdInventario);

            if (fotos.Count >= 5)
                throw new ArgumentException(
                    "Una pieza no puede tener más de 5 fotografías.");

            return datosFoto.Registrar(foto);
        }

        // =====================================================
        // LISTAR FOTOGRAFÍAS
        // =====================================================
        public List<E_InventarioFoto> ListarPorInventario(
            int idInventario)
        {
            if (idInventario <= 0)
                throw new ArgumentException(
                    "El identificador del inventario no es válido.");

            if (datosInventario.ObtenerPorId(idInventario) == null)
                throw new ArgumentException(
                    "La pieza seleccionada no existe.");

            return datosFoto.ListarPorInventario(idInventario);
        }

        // =====================================================
        // CAMBIAR FOTOGRAFÍA PRINCIPAL
        // =====================================================
        public bool CambiarPrincipal(
            int idFoto,
            int idInventario)
        {
            if (idFoto <= 0 || idInventario <= 0)
                throw new ArgumentException(
                    "Los identificadores proporcionados no son válidos.");

            if (datosInventario.ObtenerPorId(idInventario) == null)
                throw new ArgumentException(
                    "La pieza seleccionada no existe.");

            List<E_InventarioFoto> fotos =
                datosFoto.ListarPorInventario(idInventario);

            if (!fotos.Any(f => f.IdFoto == idFoto))
                throw new ArgumentException(
                    "La fotografía no pertenece a esta pieza.");

            return datosFoto.CambiarPrincipal(
                idFoto, idInventario);
        }

        // =====================================================
        // ELIMINAR FOTOGRAFÍA
        // =====================================================
        public bool Eliminar(int idFoto, int idInventario)
        {
            if (idFoto <= 0 || idInventario <= 0)
                throw new ArgumentException(
                    "Los identificadores proporcionados no son válidos.");

            if (datosInventario.ObtenerPorId(idInventario) == null)
                throw new ArgumentException(
                    "La pieza seleccionada no existe.");

            List<E_InventarioFoto> fotos =
                datosFoto.ListarPorInventario(idInventario);

            E_InventarioFoto foto =
                fotos.FirstOrDefault(f => f.IdFoto == idFoto);

            if (foto == null)
                throw new ArgumentException(
                    "La fotografía no pertenece a esta pieza.");

            return datosFoto.Eliminar(idFoto, idInventario);
        }
    }
}
