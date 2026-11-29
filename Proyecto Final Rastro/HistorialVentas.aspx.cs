
using System;
using System.Web;
using System.Web.UI;
using Entidades;
using Negocio;

namespace Proyecto_Final_Rastro
{
    public partial class HistorialVentas : Page
    {
        private readonly C_Venta negocioVenta = new C_Venta();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioActual"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            E_Usuario usuario = Session["UsuarioActual"] as E_Usuario;

            if (usuario == null)
            {
                Session.Clear();
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CargarVentas();
            }
        }

        private void CargarVentas()
        {
            try
            {
                gvVentas.DataSource = negocioVenta.Listar();
                gvVentas.DataBind();

                lblMensaje.Text = "";
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "No se pudo cargar el historial: " +
                    HttpUtility.HtmlEncode(ex.Message);

                lblMensaje.ForeColor =
                    System.Drawing.Color.FromArgb(201, 55, 44);
            }
        }
                protected void gvVentas_RowCommand(
            object sender,
            System.Web.UI.WebControls.GridViewCommandEventArgs e)
                {
                    if (e.CommandName == "VerDetalle")
                    {
                        int idVenta = Convert.ToInt32(e.CommandArgument);

                        Response.Redirect(
                            "DetalleVenta.aspx?id=" + idVenta);
                    }
                }
    }
}
