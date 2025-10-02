using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CRUD.BussinesLayer;
using CRUD.EntityLayer;

namespace CRUD.WebForm
{
    public partial class _Default : Page
    {
        EmpleadoBL empleadoBL = new EmpleadoBL();

        protected void Page_Load(object sender, EventArgs e)
        {
            MostrarEmpleados();
        }

        private void MostrarEmpleados()
        {
            List<Empleado> lista = empleadoBL.Lista();
            GVEmpleado.DataSource = lista;
            GVEmpleado.DataBind();
        }

        protected void Nuevo_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Contact.aspx?idEmpleado=0");

        }

        protected void Editar_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            var idEmpleado = btn.CommandArgument;
            Response.Redirect($"~/Contact.aspx?idEmpleado={idEmpleado}");
        }

        protected void Eliminar_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            var idEmpleado = btn.CommandArgument;
            var respuesta = empleadoBL.Eliminar(Convert.ToInt32(idEmpleado));
            if (respuesta)
                MostrarEmpleados();
        }
    }
}