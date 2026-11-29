
using System;
using System.Web;
using System.Web.UI;
using Entidades;

namespace Proyecto_Final_Rastro
{
    public partial class SiteMaster : MasterPage
    {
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

            lblNombreUsuario.Text =
                HttpUtility.HtmlEncode(usuario.NombreCompleto);

            lblRolUsuario.Text =
                HttpUtility.HtmlEncode(usuario.Rol);

            string rol = usuario.Rol.Trim();

            // Usuarios: solamente Administrador.
            phUsuarios.Visible =
                rol.Equals("Administrador",
                    StringComparison.OrdinalIgnoreCase);

            // Reportes: Administrador y Operador.
            phReportes.Visible =
                rol.Equals("Administrador",
                    StringComparison.OrdinalIgnoreCase) ||
                rol.Equals("Operador",
                    StringComparison.OrdinalIgnoreCase);
        }

        protected void btnCerrarSesion_Click(
            object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();

            Response.Redirect("~/Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
