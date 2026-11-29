
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Negocio;
using Entidades;

namespace Proyecto_Final_Rastro
{
    public partial class Categorias : System.Web.UI.Page
    {
        private readonly C_Categoria negocio = new C_Categoria();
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
            if (!IsPostBack)
            {
                CargarCategorias();
            }
        }

        // CARGAR CATEGORÍAS SEGÚN SU ESTADO
        private void CargarCategorias()
        {
            try
            {
                bool estado = Convert.ToBoolean(ddlEstado.SelectedValue);

                List<E_Categoria> categorias =
                    negocio.ListarPorEstado(estado);

                string filtro = txtBuscar.Text.Trim();

                if (!string.IsNullOrWhiteSpace(filtro))
                {
                    categorias = categorias
                        .Where(c => c.Nombre.IndexOf(
                            filtro,
                            StringComparison.OrdinalIgnoreCase) >= 0)
                        .ToList();
                }

                gvCategorias.DataSource = categorias;
                gvCategorias.DataBind();
            }
            catch (Exception)
            {
                MostrarMensaje(
                    "No se pudieron cargar las categorías.",
                    "message-error");
            }
        }

        // MENSAJES
        private void MostrarMensaje(string mensaje, string tipo)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.CssClass = "message " + tipo;
        }

        private void MostrarMensajeFormulario(string mensaje, string tipo)
        {
            lblMensajeFormulario.Text = mensaje;
            lblMensajeFormulario.CssClass = "message " + tipo;
        }

        // NUEVA CATEGORÍA
        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            if (EsVendedor())
            {
                MostrarMensaje("No tiene permisos para registrar categorías.", "message-error");
                return;
            }
            LimpiarFormulario();

            lblFormularioTitulo.Text = "Registrar categoría";
            btnGuardar.Text = "Guardar categoría";

            pnlFormulario.Visible = true;
        }

        // GUARDAR O ACTUALIZAR
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (EsVendedor())
            {
                MostrarMensaje("No tiene permisos para modificar categorías.", "message-error");
                return;
            }
            try
            {
                E_Categoria categoria = new E_Categoria();

                categoria.Nombre = txtNombre.Text.Trim();
                categoria.Descripcion = txtDescripcion.Text.Trim();

                bool resultado;

                if (string.IsNullOrWhiteSpace(hfIdCategoria.Value))
                {
                    resultado = negocio.Registrar(categoria);

                    if (!resultado)
                    {
                        MostrarMensajeFormulario(
                            "No fue posible registrar la categoría.",
                            "message-error");
                        return;
                    }

                    MostrarMensaje(
                        "Categoría registrada correctamente.",
                        "message-success");
                }
                else
                {
                    categoria.IdCategoria =
                        Convert.ToInt32(hfIdCategoria.Value);

                    resultado = negocio.Actualizar(categoria);

                    if (!resultado)
                    {
                        MostrarMensajeFormulario(
                            "No fue posible actualizar la categoría.",
                            "message-error");
                        return;
                    }

                    MostrarMensaje(
                        "Categoría actualizada correctamente.",
                        "message-success");
                }

                pnlFormulario.Visible = false;
                LimpiarFormulario();
                CargarCategorias();
            }
            catch (ArgumentException ex)
            {
                MostrarMensajeFormulario(ex.Message, "message-error");
            }
            catch (Exception)
            {
                MostrarMensajeFormulario(
                    "Ocurrió un error al guardar. Compruebe los datos e inténtelo nuevamente.",
                    "message-error");
            }
        }

        // ACCIONES DEL GRID
        protected void gvCategorias_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (EsVendedor())
            {
                MostrarMensaje("No tiene permisos para modificar categorías.", "message-error");
                return;
            }
            try
            {
                int indice = Convert.ToInt32(e.CommandArgument);

                int idCategoria = Convert.ToInt32(
                    gvCategorias.DataKeys[indice].Value);

                if (e.CommandName == "EditarCategoria")
                {
                    EditarCategoria(idCategoria);
                }
                else if (e.CommandName == "CambiarEstado")
                {
                    CambiarEstado(idCategoria);
                }
            }
            catch (Exception)
            {
                MostrarMensaje(
                    "No se pudo realizar la acción solicitada.",
                    "message-error");
            }
        }

        // EDITAR
        private void EditarCategoria(int idCategoria)
        {
            bool estado = Convert.ToBoolean(ddlEstado.SelectedValue);

            List<E_Categoria> categorias =
                negocio.ListarPorEstado(estado);

            E_Categoria categoria = categorias.Find(
                c => c.IdCategoria == idCategoria);

            if (categoria == null)
            {
                MostrarMensaje(
                    "No se encontró la categoría seleccionada.",
                    "message-error");
                return;
            }

            hfIdCategoria.Value = categoria.IdCategoria.ToString();

            txtNombre.Text = categoria.Nombre;
            txtDescripcion.Text = categoria.Descripcion;

            lblFormularioTitulo.Text = "Editar categoría";
            btnGuardar.Text = "Guardar cambios";

            lblMensajeFormulario.Text = "";
            pnlFormulario.Visible = true;
        }

        // ACTIVAR O DESACTIVAR
        private void CambiarEstado(int idCategoria)
        {
            try
            {
                bool estadoActual =
                    Convert.ToBoolean(ddlEstado.SelectedValue);

                bool nuevoEstado = !estadoActual;

                bool resultado = negocio.CambiarEstado(
                    idCategoria, nuevoEstado);

                if (resultado)
                {
                    MostrarMensaje(
                        nuevoEstado
                            ? "Categoría reactivada correctamente."
                            : "Categoría desactivada correctamente.",
                        "message-success");
                }
                else
                {
                    MostrarMensaje(
                        "No fue posible cambiar el estado de la categoría.",
                        "message-error");
                }

                CargarCategorias();
            }
            catch (ArgumentException ex)
            {
                MostrarMensaje(ex.Message, "message-error");
            }
            catch (Exception)
            {
                MostrarMensaje(
                    "Ocurrió un error al cambiar el estado.",
                    "message-error");
            }
        }

        // BUSCAR
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarCategorias();
        }

        // CAMBIAR FILTRO DE ESTADO
        protected void ddlEstado_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            CargarCategorias();
        }

        // LIMPIAR
        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = "";
            ddlEstado.SelectedValue = "true";

            CargarCategorias();
        }

        // CANCELAR
        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            pnlFormulario.Visible = false;
        }

        // LIMPIAR FORMULARIO
        private void LimpiarFormulario()
        {
            hfIdCategoria.Value = "";

            txtNombre.Text = "";
            txtDescripcion.Text = "";

            lblMensajeFormulario.Text = "";
        }
    }
}
