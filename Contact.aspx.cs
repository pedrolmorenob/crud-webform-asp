using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CRUD.EntityLayer;
using CRUD.BussinesLayer;
using System.Globalization;

namespace CRUD.WebForm
{
    public partial class Contact : Page
    {
        private static int idEmpleado = 0;
        DepartamentoBL departamentoBL = new DepartamentoBL();
        EmpleadoBL empleadoBL = new EmpleadoBL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) 
            {
                if (Request.QueryString["idEmpleado"] != null)
                {
                    idEmpleado = Convert.ToInt32(Request.QueryString["idEmpleado"].ToString());
                    if (idEmpleado != 0) 
                    {
                        lblTitulo.Text = "Editar Empleado";
                        btnSubmit.Text = "Actualizar";
                        var empleado = empleadoBL.Obtener(idEmpleado);
                        txtNombreEmpleado.Text = empleado.Nombre;
                        CargarDepartamentos(empleado.Departamento.IdDepartamento.ToString());
                        txtSueldo.Text = empleado.Sueldo.ToString();
                        txtFechaContrato.Text = Convert.ToDateTime(empleado.FechaContrato, new CultureInfo("es-ve")).ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        lblTitulo.Text = "Nuevo Empleado";
                        btnSubmit.Text = "Guardar";
                        CargarDepartamentos();
                    }
                }
                else
                {
                    Response.Redirect("~/Default.aspx");
                }
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            var empleado = new Empleado()
            {
                IdEmpleado = idEmpleado,
                Nombre = txtNombreEmpleado.Text,
                Departamento = new Departamento() { IdDepartamento = Convert.ToInt32(ddlDepartamento.SelectedValue) },
                Sueldo = Convert.ToDecimal(txtSueldo.Text, new CultureInfo("es-ve")),
                FechaContrato = txtFechaContrato.Text 
            };
            var respuesta = idEmpleado != 0 ? empleadoBL.Editar(empleado) : empleadoBL.Crear(empleado);
            if (respuesta)
                Response.Redirect("~/Default.aspx");
            else
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('No se pudo realizr la operación')", true);

        }

        private void CargarDepartamentos(string idDepartamento = "")
        {
            var lista = departamentoBL.Lista();
            ddlDepartamento.DataTextField = "Nombre";
            ddlDepartamento.DataValueField = "idDepartamento";
            ddlDepartamento.DataSource = lista;
            ddlDepartamento.DataBind();

            if (idDepartamento != "")
            {
                ddlDepartamento.SelectedValue = idDepartamento;
            }
        }
    }
}