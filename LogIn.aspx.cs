using System;

namespace ASPwebJobs
{
    public partial class LogIn : System.Web.UI.Page
    {
        private const string usuarioFijo = "admin"; // usuario permitido

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string usuarioIngresado = txtUsuario.Text.Trim();

            if (string.IsNullOrEmpty(usuarioIngresado))
            {
                lblMensaje.Text = "Debe escribir un usuario.";
                return;
            }

            if (usuarioIngresado.Equals(usuarioFijo, StringComparison.OrdinalIgnoreCase))
            {
                // Guardamos la sesión
                Session["Usuario"] = usuarioIngresado;

                // Redirigimos a la lista de jobs
                Response.Redirect("JobPage.aspx");
            }
            else
            {
                lblMensaje.Text = "Usuario incorrecto. No tiene acceso.";
            }
        }
    }
}
