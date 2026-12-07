using System;
using Dominio;
using Negocio;

namespace ServicioTecnico
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Si entra al Login, limpiamos cualquier sesión vieja
            if (!IsPostBack)
            {
                Session.Clear();
                Session.Abandon();
                lblError.Text = "";
            }
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            // 1. Validación básica
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                lblError.Text = "Completá usuario y contraseña.";
                return;
            }

            try
            {
                // 2. Llamamos a la capa Negocio, que es la que sabe hacer login
                UsuarioNegocio negocio = new UsuarioNegocio();
                Usuario usuarioLogueado = negocio.login(txtUsuario.Text.Trim(), txtContrasena.Text.Trim());

                // 3. Si devolvió null, no existe o contraseña mal
                if (usuarioLogueado == null)
                {
                    lblError.Text = "Usuario o contraseña incorrectos.";
                    return;
                }

                // 4. Si entró, guardamos TODO en Session para usarlo en toda la app
                Session["Usuario"] = usuarioLogueado;              // Objeto completo
                Session["IdUsuario"] = usuarioLogueado.IdUsuario;
                Session["Legajo"] = usuarioLogueado.Legajo;
                Session["Nombre"] = usuarioLogueado.NombreCompleto;
                Session["Rol"] = usuarioLogueado.Rol; // RECEPCIONISTA, TECNICO, ADMINISTRACION

                // 5. Según el rol, lo mandamos a su pantalla
                string rol = usuarioLogueado.Rol.ToUpper();

                if (rol == "TECNICO")
                {
                    Response.Redirect("MisReparaciones.aspx", false);
                }
                else
                {
                    // RECEPCIONISTA y ADMINISTRACION van al panel
                    Response.Redirect("Default.aspx", false);
                }
            }
            catch (Exception ex)
            {
                // Si la BD está caída, mostramos el error real para debuggear
                lblError.Text = "Error al ingresar: " + ex.Message;
            }
        }
    }
}