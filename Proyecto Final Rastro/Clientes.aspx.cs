
using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Negocio;
using Entidades;

namespace Proyecto_Final_Rastro
{
    public partial class Clientes : System.Web.UI.Page
    {
        private readonly C_Cliente negocio = new C_Cliente();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarClientes();
            }
        }

        // CARGAR CLIENTES EN EL GRID
        private void CargarClientes(string filtro = "")
        {
            try
            {
                List<E_Cliente> clientes = negocio.Buscar(filtro);

                gvClientes.DataSource = clientes;
                gvClientes.DataBind();
            }
            catch (Exception)
            {
                MostrarMensaje("No se pudieron cargar los clientes.",
                    "message-error");
            }
        }

        // MOSTRAR MENSAJES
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

        // ABRIR FORMULARIO PARA REGISTRAR
        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();

            lblFormularioTitulo.Text = "Registrar cliente";
            btnGuardar.Text = "Guardar cliente";

            pnlFormulario.Visible = true;
        }

        // GUARDAR O ACTUALIZAR
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                E_Cliente cliente = new E_Cliente();

                cliente.NombreCompleto = txtNombreCompleto.Text.Trim();
                cliente.Cedula = txtCedula.Text.Trim();
                cliente.Telefono = txtTelefono.Text.Trim();
                cliente.Correo = txtCorreo.Text.Trim();
                cliente.Direccion = txtDireccion.Text.Trim();

                bool resultado;

                if (string.IsNullOrWhiteSpace(hfIdCliente.Value))
                {
                    // REGISTRAR
                    resultado = negocio.Registrar(cliente);

                    if (resultado)
                    {
                        MostrarMensaje("Cliente registrado correctamente.",
                            "message-success");
                    }
                    else
                    {
                        MostrarMensajeFormulario(
                            "No fue posible registrar el cliente.",
                            "message-error");
                        return;
                    }
                }
                else
                {
                    // ACTUALIZAR
                    cliente.IdCliente = Convert.ToInt32(hfIdCliente.Value);

                    resultado = negocio.Actualizar(cliente);

                    if (resultado)
                    {
                        MostrarMensaje("Cliente actualizado correctamente.",
                            "message-success");
                    }
                    else
                    {
                        MostrarMensajeFormulario(
                            "No fue posible actualizar el cliente.",
                            "message-error");
                        return;
                    }
                }

                pnlFormulario.Visible = false;
                LimpiarFormulario();
                CargarClientes(txtBuscar.Text.Trim());
            }
            catch (ArgumentException ex)
            {
                MostrarMensajeFormulario(ex.Message, "message-error");
            }
            catch (Exception)
            {
                MostrarMensajeFormulario(
                    "Ocurrió un error al guardar el cliente. Verifique los datos e inténtelo nuevamente.",
                    "message-error");
            }
        }

        // ACCIONES DEL GRID
        protected void gvClientes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int indice = Convert.ToInt32(e.CommandArgument);

                int idCliente = Convert.ToInt32(
                    gvClientes.DataKeys[indice].Value);

                if (e.CommandName == "EditarCliente")
                {
                    EditarCliente(idCliente);
                }
                else if (e.CommandName == "DesactivarCliente")
                {
                    DesactivarCliente(idCliente);
                }
            }
            catch (Exception)
            {
                MostrarMensaje("No se pudo realizar la acción solicitada.",
                    "message-error");
            }
        }

        // CARGAR DATOS PARA EDITAR
        private void EditarCliente(int idCliente)
        {
            List<E_Cliente> clientes = negocio.Listar();

            E_Cliente cliente = clientes.Find(
                c => c.IdCliente == idCliente);

            if (cliente == null)
            {
                MostrarMensaje("No se encontró el cliente seleccionado.",
                    "message-error");
                return;
            }

            hfIdCliente.Value = cliente.IdCliente.ToString();

            txtNombreCompleto.Text = cliente.NombreCompleto;
            txtCedula.Text = cliente.Cedula;
            txtTelefono.Text = cliente.Telefono;
            txtCorreo.Text = cliente.Correo;
            txtDireccion.Text = cliente.Direccion;

            lblFormularioTitulo.Text = "Editar cliente";
            btnGuardar.Text = "Guardar cambios";

            lblMensajeFormulario.Text = "";
            pnlFormulario.Visible = true;
        }

        // DESACTIVAR CLIENTE
        private void DesactivarCliente(int idCliente)
        {
            try
            {
                bool resultado = negocio.Desactivar(idCliente);

                if (resultado)
                {
                    MostrarMensaje("Cliente desactivado correctamente.",
                        "message-success");
                }
                else
                {
                    MostrarMensaje("No fue posible desactivar el cliente.",
                        "message-error");
                }

                CargarClientes(txtBuscar.Text.Trim());
            }
            catch (ArgumentException ex)
            {
                MostrarMensaje(ex.Message, "message-error");
            }
            catch (Exception)
            {
                MostrarMensaje("Ocurrió un error al desactivar el cliente.",
                    "message-error");
            }
        }

        // BUSCAR
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarClientes(txtBuscar.Text.Trim());
        }

        // LIMPIAR BÚSQUEDA
        protected void btnLimpiarBusqueda_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = "";
            CargarClientes();
        }

        // CANCELAR FORMULARIO
        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            pnlFormulario.Visible = false;
        }

        // LIMPIAR CAMPOS
        private void LimpiarFormulario()
        {
            hfIdCliente.Value = "";

            txtNombreCompleto.Text = "";
            txtCedula.Text = "";
            txtTelefono.Text = "";
            txtCorreo.Text = "";
            txtDireccion.Text = "";

            lblMensajeFormulario.Text = "";
        }
    }
}
