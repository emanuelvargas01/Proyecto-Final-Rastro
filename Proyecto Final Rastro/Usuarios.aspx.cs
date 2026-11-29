
using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entidades;
using Negocio;

namespace Proyecto_Final_Rastro
{
    public partial class Usuarios : Page
    {
        private readonly C_Usuario negocio = new C_Usuario();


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

            if (!usuario.Rol.Equals(
                "Administrador",
                StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect("~/Default.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                CargarUsuarios();
            }
        }


        // CARGAR USUARIOS
        private void CargarUsuarios()
        {
            try
            {
                List<E_Usuario> usuarios;

                string filtro = txtBuscar.Text.Trim();

                if (string.IsNullOrWhiteSpace(filtro))
                {
                    usuarios = negocio.ListarUsuarios();
                }
                else
                {
                    usuarios = negocio.BuscarUsuarios(filtro);
                }

                gvUsuarios.DataSource = usuarios;
                gvUsuarios.DataBind();
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error al cargar usuarios: " + ex.Message);
            }
        }

        // ABRIR FORMULARIO NUEVO
        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();

            lblFormularioTitulo.Text = "Registrar nuevo usuario";
            pnlFormulario.Visible = true;
        }

        // GUARDAR USUARIO
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombreUsuario = txtNombreUsuario.Text.Trim();
                string nombreCompleto = txtNombreCompleto.Text.Trim();
                string rol = ddlRol.SelectedValue;
                string password = txtPassword.Text;
                string confirmarPassword = txtConfirmarPassword.Text;

                if (string.IsNullOrWhiteSpace(nombreUsuario) ||
                    string.IsNullOrWhiteSpace(nombreCompleto) ||
                    string.IsNullOrWhiteSpace(rol))
                {
                    MostrarMensajeFormulario(
                        "Complete todos los campos obligatorios.");
                    return;
                }

                if (password != confirmarPassword)
                {
                    MostrarMensajeFormulario(
                        "Las contraseñas no coinciden.");
                    return;
                }

                E_Usuario usuario = new E_Usuario();

                usuario.NombreUsuario = nombreUsuario;
                usuario.NombreCompleto = nombreCompleto;
                usuario.Rol = rol;
                usuario.Estado = chkEstado.Checked;

                if (string.IsNullOrWhiteSpace(hfIdUsuario.Value))
                {
                    // REGISTRO
                    if (string.IsNullOrWhiteSpace(password))
                    {
                        MostrarMensajeFormulario(
                            "Debe establecer una contraseña para el usuario.");
                        return;
                    }

                    negocio.RegistrarUsuario(usuario, password);

                    MostrarMensaje("Usuario registrado correctamente.");
                }
                else
                {
                    // EDICIÓN
                    usuario.IdUsuario =
                        Convert.ToInt32(hfIdUsuario.Value);

                    negocio.ActualizarUsuario(usuario);

                    if (!string.IsNullOrWhiteSpace(password))
                    {
                        negocio.ActualizarPassword(
                            usuario.IdUsuario, password);
                    }

                    MostrarMensaje("Usuario actualizado correctamente.");
                }

                pnlFormulario.Visible = false;
                LimpiarFormulario();
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                MostrarMensajeFormulario(ex.Message);
            }
        }

        // BUSCAR USUARIOS
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarUsuarios();
        }

        // LIMPIAR BÚSQUEDA
        protected void btnLimpiarBusqueda_Click(
            object sender, EventArgs e)
        {
            txtBuscar.Text = "";
            CargarUsuarios();
        }

        // CANCELAR FORMULARIO
        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            pnlFormulario.Visible = false;
            LimpiarFormulario();
        }

        // ACCIONES DE LA TABLA
        protected void gvUsuarios_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int idUsuario = Convert.ToInt32(e.CommandArgument);

                if (e.CommandName == "EditarUsuario")
                {
                    CargarFormularioEdicion(idUsuario);
                }
                else if (e.CommandName == "CambiarEstado")
                {
                    CambiarEstadoUsuario(idUsuario);
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje("No se pudo realizar la operación: " +
                    ex.Message);
            }
        }

        // CARGAR DATOS PARA EDITAR
        private void CargarFormularioEdicion(int idUsuario)
        {
            List<E_Usuario> usuarios = negocio.ListarUsuarios();

            E_Usuario seleccionado = null;

            foreach (E_Usuario usuario in usuarios)
            {
                if (usuario.IdUsuario == idUsuario)
                {
                    seleccionado = usuario;
                    break;
                }
            }

            if (seleccionado == null)
            {
                MostrarMensaje("El usuario seleccionado no existe.");
                return;
            }

            hfIdUsuario.Value = seleccionado.IdUsuario.ToString();

            txtNombreUsuario.Text = seleccionado.NombreUsuario;
            txtNombreCompleto.Text = seleccionado.NombreCompleto;
            ddlRol.SelectedValue = seleccionado.Rol;
            chkEstado.Checked = seleccionado.Estado;

            // La contraseña nunca se recupera desde la base de datos.
            txtPassword.Text = "";
            txtConfirmarPassword.Text = "";

            lblFormularioTitulo.Text = "Editar usuario";
            pnlFormulario.Visible = true;
        }

        // ACTIVAR / DESACTIVAR
        private void CambiarEstadoUsuario(int idUsuario)
        {
            E_Usuario usuarioSesion =
                Session["UsuarioActual"] as E_Usuario;

            if (usuarioSesion == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            List<E_Usuario> usuarios = negocio.ListarUsuarios();

            E_Usuario seleccionado = null;

            foreach (E_Usuario usuario in usuarios)
            {
                if (usuario.IdUsuario == idUsuario)
                {
                    seleccionado = usuario;
                    break;
                }
            }

            if (seleccionado == null)
            {
                MostrarMensaje("El usuario no existe.");
                return;
            }

            negocio.CambiarEstado(
                idUsuario,
                !seleccionado.Estado,
                usuarioSesion.IdUsuario);

            MostrarMensaje("Estado del usuario actualizado.");

            CargarUsuarios();
        }

        // LIMPIAR FORMULARIO
        private void LimpiarFormulario()
        {
            hfIdUsuario.Value = "";

            txtNombreUsuario.Text = "";
            txtNombreCompleto.Text = "";

            ddlRol.SelectedIndex = 0;

            chkEstado.Checked = true;

            txtPassword.Text = "";
            txtConfirmarPassword.Text = "";

            lblMensajeFormulario.Text = "";
        }

        // MOSTRAR MENSAJES
        private void MostrarMensaje(string mensaje)
        {
            lblMensaje.Text = mensaje;
            lblMensajeFormulario.Text = "";
        }

        private void MostrarMensajeFormulario(string mensaje)
        {
            lblMensajeFormulario.Text = mensaje;
        }
    }
}
