
using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Text;
using Entidades;
using Datos;

namespace Negocio
{
    public class C_Inventario : I_Inventario
    {
        private readonly D_Inventario datosInventario =
            new D_Inventario();

        private readonly C_Categoria negocioCategoria =
            new C_Categoria();

        private readonly I_Criptografia criptografia =
            new C_Criptografia();

        // =====================================================
        // CONSTRUIR LOS DATOS QUE SERAN FIRMADOS
        // =====================================================
        private string ConstruirDatosFirma(E_Inventario inventario)
        {
            string descripcion = inventario.Descripcion ?? "";

            string[] datos =
            {
                inventario.Nombre ?? "",
                descripcion,
                inventario.IdCategoria.ToString(
                    CultureInfo.InvariantCulture),
                inventario.MarcaVehiculo ?? "",
                inventario.ModeloVehiculo ?? "",
                inventario.AnioVehiculo.ToString(
                    CultureInfo.InvariantCulture),
                inventario.Precio.ToString(
                    "F2", CultureInfo.InvariantCulture),
                inventario.UsuarioCreador.ToString(
                    CultureInfo.InvariantCulture)
            };

            StringBuilder contenido = new StringBuilder();

            foreach (string dato in datos)
            {
                string valor = dato ?? "";

                // Longitud + contenido evita ambigüedades
                contenido.Append(valor.Length);
                contenido.Append(":");
                contenido.Append(valor);
                contenido.Append("|");
            }

            return contenido.ToString();
        }

        // =====================================================
        // VALIDAR LOS DATOS DE UNA PIEZA
        // =====================================================
        private void ValidarInventario(E_Inventario inventario)
        {
            if (inventario == null)
                throw new ArgumentException(
                    "No se recibieron los datos del inventario.");

            if (string.IsNullOrWhiteSpace(inventario.Nombre))
                throw new ArgumentException(
                    "El nombre de la pieza es obligatorio.");

            inventario.Nombre = inventario.Nombre.Trim();

            if (inventario.Nombre.Length > 150)
                throw new ArgumentException(
                    "El nombre no puede superar los 150 caracteres.");

            if (inventario.Descripcion != null)
            {
                inventario.Descripcion =
                    inventario.Descripcion.Trim();

                if (inventario.Descripcion.Length > 5000)
                    throw new ArgumentException(
                        "La descripción no puede superar los 5000 caracteres.");
            }

            if (inventario.IdCategoria <= 0)
                throw new ArgumentException(
                    "Debe seleccionar una categoría válida.");

            bool categoriaValida =
                negocioCategoria.ListarPorEstado(true)
                    .Any(c => c.IdCategoria == inventario.IdCategoria);

            if (!categoriaValida)
                throw new ArgumentException(
                    "La categoría seleccionada no existe o está inactiva.");

            if (string.IsNullOrWhiteSpace(inventario.MarcaVehiculo))
                throw new ArgumentException(
                    "La marca del vehículo es obligatoria.");

            inventario.MarcaVehiculo =
                inventario.MarcaVehiculo.Trim();

            if (inventario.MarcaVehiculo.Length > 80)
                throw new ArgumentException(
                    "La marca no puede superar los 80 caracteres.");

            if (string.IsNullOrWhiteSpace(inventario.ModeloVehiculo))
                throw new ArgumentException(
                    "El modelo del vehículo es obligatorio.");

            inventario.ModeloVehiculo =
                inventario.ModeloVehiculo.Trim();

            if (inventario.ModeloVehiculo.Length > 80)
                throw new ArgumentException(
                    "El modelo no puede superar los 80 caracteres.");

            if (inventario.AnioVehiculo < 1900 ||
                inventario.AnioVehiculo > DateTime.Now.Year + 1)
            {
                throw new ArgumentException(
                    "El año del vehículo no es válido.");
            }

            if (inventario.Precio <= 0)
                throw new ArgumentException(
                    "El precio debe ser mayor que cero.");

            if (inventario.Precio > 99999999.99m)
                throw new ArgumentException(
                    "El precio supera el máximo permitido.");

            if (inventario.Cantidad < 0)
                throw new ArgumentException(
                    "La cantidad no puede ser negativa.");
        }

        // =====================================================
        // REGISTRAR
        // =====================================================
        public int Registrar(E_Inventario inventario)
        {
            ValidarInventario(inventario);

            if (inventario.UsuarioCreador <= 0)
                throw new ArgumentException(
                    "El usuario que registra la pieza no es válido.");

            inventario.FirmaDigital =
                criptografia.FirmarRegistro(
                    ConstruirDatosFirma(inventario));

            return datosInventario.Registrar(inventario);
        }

        // =====================================================
        // LISTAR
        // =====================================================
        public List<E_Inventario> Listar(bool estado)
        {
            return datosInventario.Listar(estado);
        }

        // =====================================================
        // OBTENER POR ID
        // =====================================================
        public E_Inventario ObtenerPorId(int idInventario)
        {
            if (idInventario <= 0)
                throw new ArgumentException(
                    "El identificador de la pieza no es válido.");

            return datosInventario.ObtenerPorId(idInventario);
        }

        // =====================================================
        // BUSCAR
        // =====================================================
        public List<E_Inventario> Buscar(string filtro, bool estado)
        {
            if (string.IsNullOrWhiteSpace(filtro))
                return Listar(estado);

            filtro = filtro.Trim();

            return datosInventario.Buscar(filtro, estado);
        }

        // =====================================================
        // ACTUALIZAR
        // =====================================================
        public bool Actualizar(E_Inventario inventario)
        {
            if (inventario == null)
                throw new ArgumentException(
                    "No se recibieron los datos de la pieza.");

            if (inventario.IdInventario <= 0)
                throw new ArgumentException(
                    "El identificador de la pieza no es válido.");

            if (!datosInventario.Listar(true)
                .Any(i => i.IdInventario == inventario.IdInventario))
            {
                throw new ArgumentException(
                    "La pieza no existe o está inactiva.");
            }

            if (!inventario.UsuarioModificador.HasValue ||
                inventario.UsuarioModificador.Value <= 0)
            {
                throw new ArgumentException(
                    "El usuario que modifica la pieza no es válido.");
            }

            ValidarInventario(inventario);

            inventario.FirmaDigital =
                criptografia.FirmarRegistro(
                    ConstruirDatosFirma(inventario));

            return datosInventario.Actualizar(inventario);
        }

        // =====================================================
        // VERIFICAR FIRMA DIGITAL DE UNA PIEZA
        // =====================================================
        public bool VerificarFirma(int idInventario)
        {
            if (idInventario <= 0)
                throw new ArgumentException(
                    "El identificador de la pieza no es válido.");

            E_Inventario inventario =
                datosInventario.ObtenerPorId(idInventario);

            if (inventario == null ||
                string.IsNullOrWhiteSpace(inventario.FirmaDigital))
                return false;

            return criptografia.VerificarFirma(
                ConstruirDatosFirma(inventario),
                inventario.FirmaDigital);
        }

        // =====================================================
        // FIRMAR PIEZAS EXISTENTES SIN FIRMA
        // =====================================================
        public int FirmarRegistrosExistentes()
        {
            List<E_Inventario> inventarios =
                datosInventario.ListarTodoParaReporte();

            int firmados = 0;

            foreach (E_Inventario inventario in inventarios)
            {
                if (string.IsNullOrWhiteSpace(inventario.FirmaDigital))
                {
                    inventario.FirmaDigital =
                        criptografia.FirmarRegistro(
                            ConstruirDatosFirma(inventario));

                    if (datosInventario.GuardarFirma(
                        inventario.IdInventario,
                        inventario.FirmaDigital))
                    {
                        firmados++;
                    }
                }
            }

            return firmados;
        }

        // =====================================================
        // CAMBIAR ESTADO
        // =====================================================
        public bool CambiarEstado(
            int idInventario,
            bool estado,
            int idUsuario)
        {
            if (idInventario <= 0)
                throw new ArgumentException(
                    "El identificador de la pieza no es válido.");

            if (idUsuario <= 0)
                throw new ArgumentException(
                    "El usuario que realiza la operación no es válido.");

            if (datosInventario.ObtenerPorId(idInventario) == null)
                throw new ArgumentException(
                    "La pieza no existe.");

            return datosInventario.CambiarEstado(
                idInventario,
                estado,
                idUsuario);
        }

        // =====================================================
        // LISTAR TODO EL INVENTARIO PARA REPORTES
        // =====================================================
        public List<E_Inventario> ListarTodoParaReporte()
        {
            return datosInventario.ListarTodoParaReporte();
        }
    }
}
