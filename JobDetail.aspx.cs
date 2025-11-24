using ASPwebJobs.DAL;
using ASPwebJobs.Models;
using System;

namespace ASPWeb
{
    public partial class JobDetail : System.Web.UI.Page
    {
        private int jobId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usuario"] == null)
                Response.Redirect("LogIn.aspx");

            if (!int.TryParse(Request.QueryString["id"], out jobId))
            {
                lblMensaje.Text = "ID inválido.";
                return;
            }

            if (!IsPostBack)
                CargarJob();
        }

        private void CargarJob()
        {
            JobDAL dal = new JobDAL();
            var job = dal.GetById(jobId);

            if (job == null)
            {
                lblMensaje.Text = "El job no existe.";
                return;
            }

            txtTitle.Text = job.job_title;
            txtMin.Text = job.min_salary?.ToString();
            txtMax.Text = job.max_salary?.ToString();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            Job job = new Job
            {
                job_id = jobId,
                job_title = txtTitle.Text.Trim(),
                min_salary = string.IsNullOrWhiteSpace(txtMin.Text) ? null : (decimal?)Convert.ToDecimal(txtMin.Text),
                max_salary = string.IsNullOrWhiteSpace(txtMax.Text) ? null : (decimal?)Convert.ToDecimal(txtMax.Text)
            };

            JobDAL dal = new JobDAL();

            if (dal.UpdateJob(job))
                lblMensaje.Text = "Cambios guardados.";
            else
                lblMensaje.Text = "Error al guardar.";
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("JobPage.aspx");
        }
    }
}
