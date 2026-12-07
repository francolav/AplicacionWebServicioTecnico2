using System;
using Dominio;
using Negocio;
using System.Web.UI.WebControls;

namespace ServicioTecnico
{
    public partial class Empleados : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarEmpleados();
            }
        }

        private void CargarEmpleados()
        {
            EmpleadoNegocio negocio = new EmpleadoNegocio();
            gvEmpleados.DataSource = negocio.listar();
            gvEmpleados.DataBind();
        }

        protected void btnGuardarEmpleado_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtApellido.Text))
                return;

            Empleado nuevo = new Empleado();
            nuevo.Nombre = txtNombre.Text.Trim();
            nuevo.Apellido = txtApellido.Text.Trim();
            nuevo.Rol = ddlRol.SelectedValue;

            EmpleadoNegocio negocio = new EmpleadoNegocio();
            negocio.agregar(nuevo);

            txtNombre.Text = "";
            txtApellido.Text = "";
            ddlRol.SelectedIndex = 1; // Vuelve a TECNICO

            CargarEmpleados();
        }

        protected string Inicial(object valor)
        {
            if (valor == null || string.IsNullOrWhiteSpace(valor.ToString()))
                return "?";
            return valor.ToString().Trim().Substring(0, 1).ToUpper();
        }

        protected string ClaseRol(object rol)
        {
            if (rol == null) return "rol-otro";
            string r = rol.ToString().Trim().ToUpper();
            switch (r)
            {
                case "RECEPCIONISTA": return "rol-recepcionista";
                case "TECNICO": return "rol-tecnico";
                case "ADMINISTRACION": return "rol-administracion";
                default: return "rol-otro";
            }
        }
    }
}