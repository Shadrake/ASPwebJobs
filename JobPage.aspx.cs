using ASPwebJobs.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using ASPwebJobs.DAL;

namespace ASPWeb
{
    public partial class JobPage : System.Web.UI.Page
    {
        JobDAL dal = new JobDAL();
        /* SqlConnection connection = null;

            string ConStr = "Server=46.183.118.102,54321;" +
            "Database=AbrilEmpleados;" +
            "User Id=sa;" +
            "Password=Sql#123456789;" +
            "TrustServerCertificate=true"; */

        protected void Page_Load(object sender, EventArgs e)
        {
            /*if (!IsPostBack)
            {
                connection = new SqlConnection(ConStr);
                //btnCerrar.Enabled = false;
            }
            */
        }

       /* // ABRIR CONEXIÓN
        protected void btnAbrir_Click(object sender, EventArgs e)
        {
            string ConStr = System.Configuration.ConfigurationManager.ConnectionStrings["AbrilEmpleadosConnectionString"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(ConStr))
            {
                try
                {
                    connection.Open();
                    lblMensaje.ForeColor = System.Drawing.Color.Green;
                    lblMensaje.Text = "¡Conexión establecida!";

                    btnAbrir.Enabled = false;
                    btnCerrar.Enabled = true;
                }
                catch (Exception ex)
                {
                    lblMensaje.Text = "¡Error de conexión!";
                }
            }
        }

        // CERRAR CONEXIÓN
        protected void btnCerrar_Click(object sender, EventArgs e)
        {
            lblMensaje.ForeColor = System.Drawing.Color.Red;
            lblMensaje.Text = "Conexión cerrada.";
            btnAbrir.Enabled = true;
            btnCerrar.Enabled = false;
        }
       */

        // INSERT 1
        protected void btnInsert1_Click(object sender, EventArgs e)
        {
            JobDAL dal = new JobDAL();

            if (!dal.InsertJob1())
                lblMensaje.Text = "Error al insertar el job.";
            else
                lblMensaje.Text = "Job insertado correctamente.";
        }

        // INSERT 2
        protected void btnInsert2_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();

            if (string.IsNullOrEmpty(title))
            {
                lblMensaje.Text = "Introduzca el título del job.";
                return;
            }

            decimal valorLeido;
            decimal? minSalary = null;
            decimal? maxSalary = null;

            if (!String.IsNullOrWhiteSpace(txtMin.Text))
            {
                if (decimal.TryParse(txtMin.Text, out valorLeido))
                    minSalary = valorLeido;
            }

            if (!String.IsNullOrWhiteSpace(txtMax.Text))
            {
                if (decimal.TryParse(txtMax.Text, out valorLeido))
                    maxSalary = valorLeido;
            }

            JobDAL dal = new JobDAL();
            if (!dal.InsertJob2(title, minSalary, maxSalary))
                lblMensaje.Text = "Error al insertar el job.";
            else
                lblMensaje.Text = "Job insertado correctamente.";
        }

        // LECTURA COMÚN
        private Job LeerJob()
        {
            string title = txtTitle.Text.Trim();
            if (string.IsNullOrEmpty(title))
            {
                lblMensaje.Text = "Introduzca el título del job.";
                return null;
            }

            decimal valorLeido;
            decimal? minSalary = null;
            decimal? maxSalary = null;

            if (!String.IsNullOrWhiteSpace(txtMin.Text))
            {
                if (decimal.TryParse(txtMin.Text, out valorLeido))
                    minSalary = valorLeido;
                else
                    return null;
            }

            if (!String.IsNullOrWhiteSpace(txtMax.Text))
            {
                if (Decimal.TryParse(txtMax.Text, out valorLeido))
                    maxSalary = valorLeido;
                else
                    return null;
            }

            return new Job()
            {
                job_title = title,
                min_salary = minSalary,
                max_salary = maxSalary
            };
        }

        // INSERT 3
        protected void btnInsert3_Click(object sender, EventArgs e)
        {
            Job j = LeerJob();
            if (j == null)
            {
                lblMensaje.Text = "Error al leer el job.";
                return;
            }

            JobDAL dal = new JobDAL();
            if (!dal.InsertJob3(j))
                lblMensaje.Text = "Error al insertar el job.";
            else
                lblMensaje.Text = "Job insertado correctamente.";
        }

        // INSERT 4
        protected void btnInsert4_Click(object sender, EventArgs e)
        {
            Job j = LeerJob();
            if (j == null)
            {
                lblMensaje.Text = "Error al leer el job.";
                return;
            }

            JobDAL dal = new JobDAL();
            if (!dal.InsertJob4(j))
                lblMensaje.Text = "Error al insertar el job.";
            else
                lblMensaje.Text = "Job insertado correctamente.";
        }

        // CARGAR LISTA
        protected void btnLoadJobs_Click(object sender, EventArgs e)
        {
            JobDAL dal = new JobDAL();
            var jobList = dal.GetAll();

            listBoxJobs.DataSource = jobList;
            listBoxJobs.DataTextField = "job_title";
            listBoxJobs.DataValueField = "job_id";
            listBoxJobs.DataBind();
        }

        // ACTUALIZAR
        protected void btnUpdateJob_Click(object sender, EventArgs e)
        {
            if (listBoxJobs.SelectedItem == null)
            {
                lblMensaje.Text = "Seleccione un job de la lista.";
                return;
            }

            int selectedId = int.Parse(listBoxJobs.SelectedValue);

            Job updatedJob = LeerJob();
            if (updatedJob == null)
            {
                lblMensaje.Text = "Error al leer los datos del job.";
                return;
            }

            updatedJob.job_id = selectedId;

            JobDAL dal = new JobDAL();
            if (!dal.UpdateJob(updatedJob))
                lblMensaje.Text = "Error al actualizar el job.";
            else
                lblMensaje.Text = "Job actualizado correctamente.";
        }
    }
}
