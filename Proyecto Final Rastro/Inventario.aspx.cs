
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entidades;
using Negocio;

namespace Proyecto_Final_Rastro
{
    public partial class Inventario : Page
    {
        private readonly C_Inventario negocioInventario =
            new C_Inventario();

        private readonly C_Categoria negocioCategoria =
            new C_Categoria();

        private readonly C_InventarioFoto negocioFoto =
            new C_InventarioFoto();

        private const int TAMANO_MAXIMO = 5 * 1024 * 1024;
        private const int MAXIMO_FOTOS = 5;
        private bool EsVendedor()
        {
            E_Usuario usuario =
                Session["UsuarioActual"] as E_Usuario;

            return usuario != null &&
                usuario.Rol.Equals(
                    "Vendedor",
                    StringComparison.OrdinalIgnoreCase);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            E_Usuario usuario =
                Session["UsuarioActual"] as E_Usuario;

            if (usuario == null)
            {
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            
            if (!IsPostBack)
            {
                CargarCategorias();
                CargarInventario();
            }

        }
        // =====================================================
        // FIRMAR REGISTROS EXISTENTES
        // =====================================================
       
        // =====================================================
        // CARGAR CATEGORÍAS ACTIVAS
        // =====================================================
        private void CargarCategorias()
        {
            ddlCategoria.Items.Clear();

            ddlCategoria.Items.Add(
                new ListItem("Seleccione una categoría", ""));

            List<E_Categoria> categorias =
                negocioCategoria.ListarPorEstado(true);

            foreach (E_Categoria categoria in categorias)
            {
                ddlCategoria.Items.Add(
                    new ListItem(
                        categoria.Nombre,
                        categoria.IdCategoria.ToString()));
            }
        }

        // =====================================================
        // CARGAR INVENTARIO
        // =====================================================
        private void CargarInventario()
        {
            bool estado =
                Convert.ToBoolean(ddlEstado.SelectedValue);

            string filtro = txtBuscar.Text.Trim();

            List<E_Inventario> lista;

            if (string.IsNullOrWhiteSpace(filtro))
            {
                lista = negocioInventario.Listar(estado);
            }
            else
            {
                lista = negocioInventario.Buscar(filtro, estado);
            }

            gvInventario.DataSource = lista;
            gvInventario.DataBind();
        }

        // =====================================================
        // MOSTRAR MENSAJES
        // =====================================================
        private void MostrarMensaje(string mensaje, bool correcto)
        {
            lblMensaje.Text = HttpUtility.HtmlEncode(mensaje);

            lblMensaje.ForeColor = correcto
                ? System.Drawing.Color.DarkGreen
                : System.Drawing.Color.Firebrick;
        }

        private void MostrarMensajeFormulario(
            string mensaje, bool correcto)
        {
            lblMensajeFormulario.Text =
                HttpUtility.HtmlEncode(mensaje);

            lblMensajeFormulario.ForeColor = correcto
                ? System.Drawing.Color.DarkGreen
                : System.Drawing.Color.Firebrick;
        }

        // =====================================================
        // NUEVA PIEZA
        // =====================================================
        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            if (EsVendedor())
            {
                MostrarMensaje("No tiene permisos para registrar piezas.", false);
                return;
            }
            LimpiarFormulario();

            CargarCategorias();

            lblFormularioTitulo.Text = "Registrar pieza";

            pnlFormulario.Visible = true;

            MostrarMensaje("", true);
        }

        // =====================================================
        // GUARDAR PIEZA
        // =====================================================
        protected void btnGuardar_Click(object sender, EventArgs e)
        {

            try
            {
                E_Usuario usuario =
                    Session["UsuarioActual"] as E_Usuario;

                if (usuario == null)
                    throw new ArgumentException(
                        "La sesión ha expirado. Inicie sesión nuevamente.");

                int idCategoria;
                int anio;
                int cantidad;
                decimal precio;
                if (EsVendedor())
                {
                    MostrarMensaje("No tiene permisos para modificar el inventario.", false);
                    return;
                }
                if (!int.TryParse(ddlCategoria.SelectedValue,
                    out idCategoria))
                {
                    throw new ArgumentException(
                        "Seleccione una categoría válida.");
                }

                if (!int.TryParse(txtAnio.Text, out anio))
                {
                    throw new ArgumentException(
                        "Ingrese un año válido.");
                }

                if (!decimal.TryParse(
                    txtPrecio.Text,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out precio))
                {
                    throw new ArgumentException(
                        "Ingrese un precio válido. Ejemplo: 125.50");
                }

                if (!int.TryParse(txtCantidad.Text, out cantidad))
                {
                    throw new ArgumentException(
                        "Ingrese una cantidad válida.");
                }

                // Validar las fotografías antes de guardar la pieza.
                ValidarArchivosSeleccionados();

                E_Inventario inventario = new E_Inventario
                {
                    Nombre = txtNombre.Text,
                    Descripcion = txtDescripcion.Text,
                    IdCategoria = idCategoria,
                    MarcaVehiculo = txtMarca.Text,
                    ModeloVehiculo = txtModelo.Text,
                    AnioVehiculo = anio,
                    Precio = precio,
                    Cantidad = cantidad
                };

                int idInventario;

                if (string.IsNullOrWhiteSpace(hfIdInventario.Value))
                {
                    inventario.UsuarioCreador = usuario.IdUsuario;

                    idInventario =
                        negocioInventario.Registrar(inventario);
                }
                else
                {
                    inventario.IdInventario =
                        Convert.ToInt32(hfIdInventario.Value);

                    inventario.UsuarioModificador =
                        usuario.IdUsuario;

                    bool actualizado =
                        negocioInventario.Actualizar(inventario);

                    if (!actualizado)
                        throw new Exception(
                            "No se pudo actualizar la pieza.");

                    idInventario = inventario.IdInventario;
                }

                // Guardar las fotografías seleccionadas.
                GuardarFotografias(idInventario);

                pnlFormulario.Visible = false;

                LimpiarFormulario();

                CargarInventario();

                MostrarMensaje(
                    "La pieza se guardó correctamente.",
                    true);
            }
            catch (ArgumentException ex)
            {
                MostrarMensajeFormulario(ex.Message, false);
            }
            catch (Exception ex)
            {
                MostrarMensaje(
                    "Ocurrió un error al guardar la pieza: " +
                    ex.Message,
                    false);
            }
        }

        // =====================================================
        // VALIDAR ARCHIVOS SELECCIONADOS
        // =====================================================
        private void ValidarArchivosSeleccionados()
        {
            if (!fuFotos.HasFiles)
                return;

            if (fuFotos.PostedFiles.Count > MAXIMO_FOTOS)
                throw new ArgumentException(
                    "Solo puede seleccionar un máximo de 5 fotografías.");

            foreach (HttpPostedFile archivo in fuFotos.PostedFiles)
            {
                if (archivo.ContentLength <= 0)
                    throw new ArgumentException(
                        "Una de las fotografías está vacía.");

                if (archivo.ContentLength > TAMANO_MAXIMO)
                    throw new ArgumentException(
                        "Cada fotografía debe pesar como máximo 5 MB.");

                try
                {
                    using (System.Drawing.Image imagen = System.Drawing.Image.FromStream(
                        archivo.InputStream, false, true))
                    {
                        bool formatoValido =
                            imagen.RawFormat.Guid == ImageFormat.Jpeg.Guid ||
                            imagen.RawFormat.Guid == ImageFormat.Png.Guid;

                        if (!formatoValido)
                            throw new ArgumentException(
                                "Solo se permiten imágenes JPG, JPEG o PNG.");

                        if (imagen.Width > 6000 ||
                            imagen.Height > 6000 ||
                            (long)imagen.Width * imagen.Height > 20000000)
                        {
                            throw new ArgumentException(
                                "La resolución de una fotografía es demasiado grande.");
                        }
                    }
                }
                catch (ArgumentException)
                {
                    throw;
                }
                catch
                {
                    throw new ArgumentException(
                        "Uno de los archivos seleccionados no es una imagen válida.");
                }
                finally
                {
                    archivo.InputStream.Position = 0;
                }
            }
        }

        //Guardar las fotografías seleccionadas en la carpeta del servidor y registrar sus rutas en la base de datos.
        private void GuardarFotografias(int idInventario)
        {
            if (!fuFotos.HasFiles)
                return;

            string carpetaVirtual = "~/Imagenes/Inventario/";

            string carpetaFisica =
                Server.MapPath(carpetaVirtual);

            if (!Directory.Exists(carpetaFisica))
            {
                Directory.CreateDirectory(carpetaFisica);
            }

            List<E_InventarioFoto> fotosExistentes =
                negocioFoto.ListarPorInventario(idInventario);

            bool yaTienePrincipal =
                fotosExistentes.Any(f => f.EsPrincipal);

            foreach (HttpPostedFile archivo in fuFotos.PostedFiles)
            {
                string nombreSeguro =
                    Guid.NewGuid().ToString("N") + ".jpg";

                string rutaFisica =
                    Path.Combine(carpetaFisica, nombreSeguro);

                string rutaVirtual =
                    carpetaVirtual + nombreSeguro;

                try
                {
                    // Se vuelve a codificar la imagen como JPEG.
                    // No se utiliza el nombre enviado por el navegador.
                    using (System.Drawing.Image imagen = System.Drawing.Image.FromStream(
                        archivo.InputStream, false, true))
                    {
                        imagen.Save(rutaFisica, ImageFormat.Jpeg);
                    }

                    E_InventarioFoto foto = new E_InventarioFoto
                    {
                        IdInventario = idInventario,
                        RutaArchivo = rutaVirtual,
                        NombreArchivo = nombreSeguro,
                        EsPrincipal = !yaTienePrincipal
                    };

                    negocioFoto.Registrar(foto);

                    yaTienePrincipal = true;
                }
                catch
                {
                    if (File.Exists(rutaFisica))
                        File.Delete(rutaFisica);

                    throw;
                }
            }
        }

        // =====================================================
        // ACCIONES DE LA TABLA
        // =====================================================
        protected void gvInventario_RowCommand(
     object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (EsVendedor() &&
                    (e.CommandName == "Editar" ||
                     e.CommandName == "CambiarEstado"))
                {
                    MostrarMensaje(
                        "No tiene permisos para modificar el inventario.",
                        false);
                    return;
                }

                int indice = Convert.ToInt32(e.CommandArgument);

                int idInventario = Convert.ToInt32(
                    gvInventario.DataKeys[indice].Value);

                if (e.CommandName == "Editar")
                {
                    EditarPieza(idInventario);
                }
                else if (e.CommandName == "CambiarEstado")
                {
                    CambiarEstado(idInventario);
                }
                else if (e.CommandName == "VerDetalle")
                {
                    MostrarDetalle(idInventario);
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje(
                    "No se pudo realizar la operación: " + ex.Message,
                    false);
            }
        }
        // =====================================================
        // MOSTRAR DETALLE DE LA PIEZA
        // =====================================================
        private void MostrarDetalle(int idInventario)
        {
            // Obtener información de la pieza.
            E_Inventario inventario =
                negocioInventario.ObtenerPorId(idInventario);

            if (inventario == null)
            {
                throw new ArgumentException(
                    "No se encontró la pieza seleccionada.");
            }

            // Mostrar los datos generales.
            lblDetalleNombre.Text =
                HttpUtility.HtmlEncode(inventario.Nombre);

            lblDetalleCategoria.Text =
                HttpUtility.HtmlEncode(inventario.NombreCategoria);

            lblDetalleMarca.Text =
                HttpUtility.HtmlEncode(inventario.MarcaVehiculo);

            lblDetalleModelo.Text =
                HttpUtility.HtmlEncode(inventario.ModeloVehiculo);

            lblDetalleAnio.Text =
                inventario.AnioVehiculo.ToString();

            lblDetallePrecio.Text =
                "B/. " + inventario.Precio.ToString(
                    "N2", CultureInfo.InvariantCulture);

            lblDetalleCantidad.Text =
                inventario.Cantidad.ToString();

            lblDetalleEstado.Text =
                inventario.Estado ? "Activa" : "Inactiva";

            lblDetalleDescripcion.Text =
                HttpUtility.HtmlEncode(
                    string.IsNullOrWhiteSpace(inventario.Descripcion)
                        ? "Sin descripción registrada."
                        : inventario.Descripcion);

            // Obtener las fotografías de la pieza.
            List<E_InventarioFoto> fotografias =
                negocioFoto.ListarPorInventario(idInventario);

            rptFotos.DataSource = fotografias;
            rptFotos.DataBind();

            // Mostrar u ocultar el mensaje de fotografías.
            lblDetalleSinFotos.Visible =
                fotografias == null || fotografias.Count == 0;

            // Mostrar el panel de detalle.
            pnlDetalle.Visible = true;

            // Ocultar el formulario de registro o edición.
            pnlFormulario.Visible = false;

            MostrarMensaje("", true);
        }

        // =====================================================
        // EDITAR PIEZA
        // =====================================================
        private void EditarPieza(int idInventario)
        {
            E_Inventario inventario =
                negocioInventario.ObtenerPorId(idInventario);

            if (inventario == null || !inventario.Estado)
                throw new ArgumentException(
                    "La pieza no existe o está inactiva.");

            CargarCategorias();

            hfIdInventario.Value =
                inventario.IdInventario.ToString();

            txtNombre.Text = inventario.Nombre;

            txtDescripcion.Text =
                inventario.Descripcion;

            ddlCategoria.SelectedValue =
                inventario.IdCategoria.ToString();

            txtMarca.Text = inventario.MarcaVehiculo;

            txtModelo.Text = inventario.ModeloVehiculo;

            txtAnio.Text =
                inventario.AnioVehiculo.ToString();

            txtPrecio.Text =
                inventario.Precio.ToString(
                    "0.00", CultureInfo.InvariantCulture);

            txtCantidad.Text =
                inventario.Cantidad.ToString();

            lblFormularioTitulo.Text = "Editar pieza";

            pnlFormulario.Visible = true;

            MostrarMensajeFormulario(
                "Puede modificar los datos y agregar fotografías.",
                true);

            MostrarMensaje("", true);
        }

        // =====================================================
        // ACTIVAR O DESACTIVAR PIEZA
        // =====================================================
        private void CambiarEstado(int idInventario)
        {
            E_Usuario usuario =
                Session["UsuarioActual"] as E_Usuario;

            if (usuario == null)
                throw new ArgumentException(
                    "La sesión ha expirado.");

            E_Inventario inventario =
                negocioInventario.ObtenerPorId(idInventario);

            if (inventario == null)
                throw new ArgumentException(
                    "La pieza no existe.");

            bool nuevoEstado = !inventario.Estado;

            negocioInventario.CambiarEstado(
                idInventario,
                nuevoEstado,
                usuario.IdUsuario);

            CargarInventario();

            MostrarMensaje(
                nuevoEstado
                    ? "La pieza fue activada correctamente."
                    : "La pieza fue desactivada correctamente.",
                true);
        }

        // =====================================================
        // COMANDOS DEL REPEATER DE FOTOGRAFÍAS
        // =====================================================
        protected void rptFotos_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (EsVendedor())
            {
                MostrarMensaje("No tiene permisos para eliminar fotografías.", false);
                return;
            }
            try
            {
                if (e.CommandName == "EliminarFoto")
                {
                    int idFoto = Convert.ToInt32(e.CommandArgument);

                    // Asegúrate de tener el idInventario actual disponible (ej. en un HiddenField)
                    if (string.IsNullOrWhiteSpace(hfIdInventario.Value))
                        throw new ArgumentException("No se encontró el identificador de la pieza.");

                    int idInventario = Convert.ToInt32(hfIdInventario.Value);

                    // Verifica el orden exacto de parámetros en C_InventarioFoto.Eliminar(idFoto, idInventario)
                    negocioFoto.Eliminar(idFoto, idInventario);

                    List<E_InventarioFoto> fotografias =
                        negocioFoto.ListarPorInventario(idInventario);

                    rptFotos.DataSource = fotografias;
                    rptFotos.DataBind();

                    lblDetalleSinFotos.Visible =
                        fotografias == null || fotografias.Count == 0;
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje(
                    "No se pudo eliminar la fotografía: " + ex.Message,
                    false);
            }
        }

        // =====================================================
        // BUSCAR
        // =====================================================
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarInventario();
        }

        // =====================================================
        // CAMBIO DE ESTADO DEL FILTRO
        // =====================================================
        protected void ddlEstado_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            CargarInventario();
        }

        // =====================================================
        // LIMPIAR BÚSQUEDA
        // =====================================================
        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = "";

            ddlEstado.SelectedValue = "true";

            CargarInventario();

            MostrarMensaje("", true);
        }

        // =====================================================
        // CANCELAR FORMULARIO
        // =====================================================
        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            pnlFormulario.Visible = false;

            LimpiarFormulario();

            MostrarMensajeFormulario("", true);
        }
        // =====================================================
        // CERRAR DETALLE
        // =====================================================
        protected void btnCerrarDetalle_Click(
            object sender, EventArgs e)
        {
            pnlDetalle.Visible = false;
        }
        // =====================================================
        // LIMPIAR CAMPOS
        // =====================================================
        private void LimpiarFormulario()
        {
            hfIdInventario.Value = "";

            txtNombre.Text = "";
            txtDescripcion.Text = "";
            txtMarca.Text = "";
            txtModelo.Text = "";
            txtAnio.Text = "";
            txtPrecio.Text = "";
            txtCantidad.Text = "";

            if (ddlCategoria.Items.Count > 0)
                ddlCategoria.SelectedIndex = 0;

            MostrarMensajeFormulario("", true);
        }
    }
}
