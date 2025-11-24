using ASPwebJobs.DAL;
using ASPwebJobs.Models;
using System;
using System.Linq;

namespace ASPWeb
{
    public partial class JobPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usuario"] == null)
                Response.Redirect("LogIn.aspx");
        }

        // Cargar lista de jobs
        protected void btnLoadJobs_Click(object sender, EventArgs e)
        {
            CargarLista();
        }

        private void CargarLista()
        {
            JobDAL dal = new JobDAL();
            var jobList = dal.GetAll();

            listBoxJobs.DataSource = jobList;
            listBoxJobs.DataTextField = "DisplayText"; // título + min + max
            listBoxJobs.DataValueField = "job_id";
            listBoxJobs.DataBind();
        }

        // Ver detalle del job seleccionado
        protected void btnVerDetalle_Click(object sender, EventArgs e)
        {
            if (listBoxJobs.SelectedItem == null)
            {
                lblMensaje.Text = "Seleccione un job de la lista.";
                return;
            }

            string id = listBoxJobs.SelectedValue;
            Response.Redirect("JobDetail.aspx?id=" + id);
        }

        // Agregar un nuevo job
        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            string titulo = txtNewTitle.Text.Trim();
            if (string.IsNullOrEmpty(titulo))
            {
                lblMensaje.Text = "Introduce un título para el nuevo job.";
                return;
            }

            Job nuevoJob = new Job
            {
                job_title = titulo,
                min_salary = null,
                max_salary = null
            };

            JobDAL dal = new JobDAL();
            if (dal.InsertJob3(nuevoJob)) // usamos InsertJob3 que recibe un Job
            {
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = "Job agregado correctamente.";
                txtNewTitle.Text = "";
                CargarLista();
            }
            else
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Error al agregar el job.";
            }
        }

        // Eliminar el job seleccionado
        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (listBoxJobs.SelectedItem == null)
            {
                lblMensaje.Text = "Seleccione un job para eliminar.";
                return;
            }

            int id = int.Parse(listBoxJobs.SelectedValue);
            JobDAL dal = new JobDAL();

            if (dal.DeleteJob(id))
            {
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = "Job eliminado correctamente.";
                CargarLista();
            }
            else
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Error al eliminar el job.";
            }
        }
    }
}
