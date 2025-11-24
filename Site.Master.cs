using System;

namespace ASPwebJobs
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usuario"] != null)
            {
                lblUsuario.Text = Session["Usuario"].ToString();
                btnCerrarSesion.Visible = true;
            }
            else
            {
                lblUsuario.Text = "";
                btnCerrarSesion.Visible = false;
            }
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear(); // Borra todas las variables de sesión
            Response.Redirect("LogIn.aspx"); // Redirige al login
        }
    }
}
