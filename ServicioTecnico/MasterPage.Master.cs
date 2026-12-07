using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ServicioTecnico
{
    public partial class MasterPage : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           

            // 1. ¿Qué página me está pidiendo?
            string paginaActual = System.IO.Path.GetFileName(Request.Path).ToUpper();

            // 2. Páginas que NO necesitan estar logueado
            // Login nunca usa Master, pero lo dejamos por las dudas.
            // CrearUsuario SÍ usa Master, y tiene que dejar entrar al primer admin sin sesión.
            bool esPaginaPublica = paginaActual == "LOGIN.ASPX" || paginaActual == "CREARUSUARIO.ASPX";

            if (!esPaginaPublica)
            {
                // 3. Si no hay sesión, lo pateamos a Login
                if (Session["Usuario"] == null)
                {
                    Response.Redirect("Login.aspx", false);
                    return;
                }
            }

            // 4. Si hay sesión, mostramos nombre y rol y controlamos menús
            if (Session["Usuario"] != null)
            {
                Usuario usuario = (Usuario)Session["Usuario"];
                string rol = usuario.Rol.ToUpper();

                if (!IsPostBack)
                {
                    lblNombreUsuario.Text = usuario.NombreCompleto;
                    lblRol.Text = usuario.Rol;
                }

                ControlarMenuPorRol(rol);
            }
            else
            {
                // Sin sesión en página pública: ocultamos todo menos lo básico
                if (lnkInicio != null) lnkInicio.Visible = false;
                if (lnkEmpleados != null) lnkEmpleados.Visible = false;
                if (lnkClientes != null) lnkClientes.Visible = false;
                if (lnkReparaciones != null) lnkReparaciones.Visible = false;
                if (lnkMisReparaciones != null) lnkMisReparaciones.Visible = false;
                if (lnkCrearUsuario != null) lnkCrearUsuario.Visible = false;
                if (btnSalir != null) btnSalir.Visible = false;
            }

            if (!IsPostBack)
            {
                Usuario usuario = (Usuario)Session["Usuario"];
                lblNombreUsuario.Text = usuario.NombreCompleto;
                lblRol.Text = usuario.Rol;
                // Iniciales: Lavarda, Franco -> LF
                string[] partes = usuario.NombreCompleto.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (partes.Length >= 2)
                    lblIniciales.Text = partes[0].Substring(0, 1).ToUpper() + partes[1].Substring(0, 1).ToUpper();
            }
        }

        private void ControlarMenuPorRol(string rol)
        {
            // Primero mostramos todo
            if (lnkInicio != null) lnkInicio.Visible = true;
            if (lnkEmpleados != null) lnkEmpleados.Visible = true;
            if (lnkClientes != null) lnkClientes.Visible = true;
            if (lnkReparaciones != null) lnkReparaciones.Visible = true;
            if (lnkMisReparaciones != null) lnkMisReparaciones.Visible = true;
            if (lnkCrearUsuario != null) lnkCrearUsuario.Visible = true;
            if (btnSalir != null) btnSalir.Visible = true;

            // Después ocultamos según rol
            if (rol == "TECNICO")
            {
                // Técnico solo ve Mis Reparaciones, no gestiona empleados ni clientes
                if (lnkEmpleados != null) lnkEmpleados.Visible = false;
                if (lnkClientes != null) lnkClientes.Visible = false;
                if (lnkReparaciones != null) lnkReparaciones.Visible = false;
                if (lnkCrearUsuario != null) lnkCrearUsuario.Visible = false;
                // Inicio sí lo dejamos, pero lo podés ocultar si querés
            }
            else if (rol == "RECEPCIONISTA")
            {
                // Recepcionista gestiona clientes y reparaciones, no empleados ni usuarios
                if (lnkEmpleados != null) lnkEmpleados.Visible = false;
                if (lnkMisReparaciones != null) lnkMisReparaciones.Visible = false;
                if (lnkCrearUsuario != null) lnkCrearUsuario.Visible = false;
            }
            else if (rol == "ADMINISTRACION")
            {
                // Administración ve TODO, incluso Crear Usuario
                // No ocultamos nada
            }
        }

        protected void btnSalir_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx", false);
        }
    }
}