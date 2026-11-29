
using System;
using Negocio;
using Entidades;

namespace Proyecto_Final_Rastro
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            E_Usuario usuario =
                Session["UsuarioActual"] as E_Usuario;

            if (usuario != null)
            {
                Response.Redirect("~/Default.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(usuario) ||
                string.IsNullOrWhiteSpace(password))
            {
                lblMensaje.Text = "Ingrese su usuario y contraseña.";
                return;
            }

            C_Usuario negocio = new C_Usuario();

            E_Usuario usuarioActual = negocio.Login(usuario, password);

            if (usuarioActual == null)
            {
                lblMensaje.Text = "Usuario o contraseña incorrectos.";
                return;
            }

            Session["UsuarioActual"] = usuarioActual;

            Response.Redirect("~/Default.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
