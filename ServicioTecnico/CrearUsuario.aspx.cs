using System;
using Dominio;
using Negocio;

namespace ServicioTecnico
{
    public partial class CrearUsuario : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UsuarioNegocio uNegocio = new UsuarioNegocio();
            bool yaHayUsuarios = uNegocio.existeAlgunUsuario();

            // SEGURIDAD: Si ya hay usuarios, solo ADMINISTRACION puede crear
            if (yaHayUsuarios)
            {
                if (Session["Rol"] == null || Session["Rol"].ToString().ToUpper() != "ADMINISTRACION")
                {
                    Response.Redirect("Login.aspx", false);
                    return;
                }
            }
            else
            {
                // Es el primer usuario, mostramos el aviso
                pnlPrimerAdmin.Visible = true;
            }

            if (!IsPostBack)
            {
                CargarEmpleados();
            }
        }

        private void CargarEmpleados()
        {
            UsuarioNegocio negocio = new UsuarioNegocio();
            var lista = negocio.listarEmpleadosSinUsuario();

            ddlEmpleado.DataSource = lista;
            ddlEmpleado.DataBind();

            if (lista.Count == 0)
            {
                lblError.Text = "No hay empleados sin usuario. Dá de alta un empleado primero en Empleados.";
                btnCrear.Enabled = false;
            }
        }

        protected void btnCrear_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            lblOk.Text = "";

            // Validaciones
            if (ddlEmpleado.SelectedValue == null || string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                lblError.Text = "Completá todos los campos.";
                return;
            }
            if (txtContrasena.Text.Length < 4)
            {
                lblError.Text = "La contraseña debe tener al menos 4 caracteres.";
                return;
            }
            if (txtContrasena.Text != txtRepetir.Text)
            {
                lblError.Text = "Las contraseñas no coinciden.";
                return;
            }

            try
            {
                UsuarioNegocio negocio = new UsuarioNegocio();
                negocio.crearUsuario(ddlEmpleado.SelectedValue, txtUsuario.Text.Trim(), txtContrasena.Text.Trim());

                lblOk.Text = "Usuario '" + txtUsuario.Text.Trim() + "' creado correctamente. Ya podés ingresar con él.";
                txtUsuario.Text = "";
                txtContrasena.Text = "";
                txtRepetir.Text = "";
                CargarEmpleados();
            }
            catch (Exception ex)
            {
                // Si el usuario ya existe, SQL tira error por el UNIQUE
                if (ex.Message.Contains("UNIQUE") || ex.Message.Contains("duplicada") || ex.Message.Contains("duplicate"))
                    lblError.Text = "Ese nombre de usuario ya existe, elegí otro.";
                else
                    lblError.Text = "Error: " + ex.Message;
            }
        }
    }
}