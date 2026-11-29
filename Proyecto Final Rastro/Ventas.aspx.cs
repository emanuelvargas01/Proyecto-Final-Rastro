
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using Entidades;
using Negocio;

namespace Proyecto_Final_Rastro
{
    public partial class Ventas : Page
    {
        private readonly C_Venta negocioVenta = new C_Venta();
        private readonly C_Cliente negocioCliente = new C_Cliente();
        private readonly C_Inventario negocioInventario = new C_Inventario();

        private const string CLAVE_CARRITO = "CarritoVenta";

        private List<E_DetalleVenta> Carrito
        {
            get
            {
                if (Session[CLAVE_CARRITO] == null)
                {
                    Session[CLAVE_CARRITO] =
                        new List<E_DetalleVenta>();
                }

                return (List<E_DetalleVenta>)Session[CLAVE_CARRITO];
            }
            set
            {
                Session[CLAVE_CARRITO] = value;
            }
        }

        // =========================================
        // CARGA INICIAL
        // =========================================
        protected void Page_Load(object sender, EventArgs e)
        {
            E_Usuario usuario =
                Session["UsuarioActual"] as E_Usuario;

            if (usuario == null)
            {
                Session.Clear();
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                CargarClientes();
                CargarUsuario();
                CargarProductos("");
                ActualizarCarrito();
            }
        }

        // =========================================
        // CARGAR CLIENTES
        // =========================================
        private void CargarClientes()
        {
            ddlCliente.DataSource = negocioCliente.Listar();

            ddlCliente.DataTextField = "NombreCompleto";
            ddlCliente.DataValueField = "IdCliente";

            ddlCliente.DataBind();

            ddlCliente.Items.Insert(
                0,
                new ListItem("-- Seleccione un cliente --", "")
            );
        }

        // =========================================
        // CARGAR USUARIO ACTUAL
        // =========================================
        private void CargarUsuario()
        {
            E_Usuario usuario =
                (E_Usuario)Session["UsuarioActual"];

            txtUsuario.Text = usuario.NombreCompleto;
        }

        // =========================================
        // CARGAR PRODUCTOS DISPONIBLES
        // =========================================
        private void CargarProductos(string filtro)
        {
            gvProductos.DataSource =
                negocioInventario.Buscar(filtro, true);

            gvProductos.DataBind();
        }

        // =========================================
        // BUSCAR PRODUCTOS
        // =========================================
        protected void btnBuscarProducto_Click(
            object sender, EventArgs e)
        {
            CargarProductos(txtBuscarProducto.Text.Trim());
        }

        // =========================================
        // AGREGAR PRODUCTO AL CARRITO
        // =========================================
        protected void gvProductos_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Agregar")
                return;

            try
            {
                int idInventario =
                    Convert.ToInt32(e.CommandArgument);

                E_Inventario producto =
                    negocioInventario.ObtenerPorId(idInventario);

                if (producto == null || !producto.Estado)
                {
                    MostrarMensaje(
                        "El producto no está disponible.",
                        false);
                    return;
                }

                if (producto.Cantidad <= 0)
                {
                    MostrarMensaje(
                        "Este producto no tiene existencias.",
                        false);
                    return;
                }

                List<E_DetalleVenta> carrito = Carrito;

                E_DetalleVenta existente =
                    carrito.Find(x =>
                        x.IdInventario == idInventario);

                if (existente != null)
                {
                    if (existente.Cantidad >= producto.Cantidad)
                    {
                        MostrarMensaje(
                            "No puedes agregar más unidades de las disponibles.",
                            false);
                        return;
                    }

                    existente.Cantidad++;
                    existente.SubtotalLinea =
                        existente.Cantidad * producto.Precio;
                }
                else
                {
                    E_DetalleVenta nuevo =
                        new E_DetalleVenta();

                    nuevo.IdInventario = producto.IdInventario;
                    nuevo.NombreProducto = producto.Nombre;
                    nuevo.Cantidad = 1;
                    nuevo.PrecioUnitario = producto.Precio;
                    nuevo.SubtotalLinea = producto.Precio;

                    carrito.Add(nuevo);
                }

                Carrito = carrito;

                ActualizarCarrito();

                MostrarMensaje(
                    "Producto agregado al carrito.",
                    true);
            }
            catch (Exception ex)
            {
                MostrarMensaje(
                    "No se pudo agregar el producto: " + ex.Message,
                    false);
            }
        }

        // =========================================
        // ELIMINAR PRODUCTO DEL CARRITO
        // =========================================
        protected void gvCarrito_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Eliminar")
                return;

            try
            {
                int idInventario =
                    Convert.ToInt32(e.CommandArgument);

                List<E_DetalleVenta> carrito = Carrito;

                carrito.RemoveAll(x =>
                    x.IdInventario == idInventario);

                Carrito = carrito;

                ActualizarCarrito();

                MostrarMensaje(
                    "Producto eliminado del carrito.",
                    true);
            }
            catch (Exception ex)
            {
                MostrarMensaje(
                    "No se pudo eliminar el producto: " + ex.Message,
                    false);
            }
        }

        // =========================================
        // ACTUALIZAR CARRITO Y TOTALES
        // =========================================
        private void ActualizarCarrito()
        {
            List<E_DetalleVenta> carrito = Carrito;

            gvCarrito.DataSource = carrito;
            gvCarrito.DataBind();

            decimal subtotal = 0;

            foreach (E_DetalleVenta detalle in carrito)
            {
                subtotal += detalle.SubtotalLinea;
            }

            decimal itbms = Math.Round(
                subtotal * 0.07m,
                2,
                MidpointRounding.AwayFromZero);

            decimal total = subtotal + itbms;

            lblSubtotal.Text = "B/. " +
                subtotal.ToString("N2");

            lblItbms.Text = "B/. " +
                itbms.ToString("N2");

            lblTotal.Text = "B/. " +
                total.ToString("N2");
        }

        // =========================================
        // LIMPIAR CARRITO
        // =========================================
        protected void btnLimpiarCarrito_Click(
            object sender, EventArgs e)
        {
            Carrito = new List<E_DetalleVenta>();

            ActualizarCarrito();

            MostrarMensaje(
                "El carrito ha sido limpiado.",
                true);
        }

        // =========================================
        // REGISTRAR VENTA
        // =========================================
        protected void btnRegistrarVenta_Click(
            object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ddlCliente.SelectedValue))
                {
                    MostrarMensaje(
                        "Debes seleccionar un cliente.",
                        false);
                    return;
                }

                List<E_DetalleVenta> carrito = Carrito;

                if (carrito.Count == 0)
                {
                    MostrarMensaje(
                        "Agrega al menos un producto al carrito.",
                        false);
                    return;
                }

                E_Usuario usuario =
                    (E_Usuario)Session["UsuarioActual"];

                E_Venta venta = new E_Venta();

                venta.IdCliente =
                    Convert.ToInt32(ddlCliente.SelectedValue);

                venta.IdUsuario = usuario.IdUsuario;

                int idVenta = negocioVenta.Registrar(
                    venta,
                    carrito);

                // La venta se registró correctamente.
                Carrito = new List<E_DetalleVenta>();

                ActualizarCarrito();

                CargarProductos(txtBuscarProducto.Text.Trim());

                MostrarMensaje(
                    "¡Venta registrada correctamente! Número de venta: "
                    + idVenta,
                    true);

                ddlCliente.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MostrarMensaje(
                    "No se pudo registrar la venta: " + ex.Message,
                    false);

                CargarProductos(txtBuscarProducto.Text.Trim());
            }
        }

        // =========================================
        // MOSTRAR MENSAJES
        // =========================================
        private void MostrarMensaje(string mensaje, bool correcto)
        {
            lblMensaje.Text = HttpUtility.HtmlEncode(mensaje);

            lblMensaje.ForeColor = correcto
                ? System.Drawing.Color.FromArgb(22, 132, 91)
                : System.Drawing.Color.FromArgb(201, 55, 44);
        }
    }
}
