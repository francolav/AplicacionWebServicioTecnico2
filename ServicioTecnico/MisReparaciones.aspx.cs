using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using Dominio;
using Negocio;

namespace ServicioTecnico
{
    public partial class MisReparaciones : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usuario"] == null)
            {
                Response.Redirect("Login.aspx", false);
                return;
            }

            if (!IsPostBack)
            {
                Usuario usuario = (Usuario)Session["Usuario"];
                lblSubtitulo.Text = "Reparaciones asignadas a " + usuario.NombreCompleto + " (" + usuario.Rol + ")";
                CargarReparaciones();
            }
        }

        private void CargarReparaciones()
        {
            try
            {
                Usuario usuario = (Usuario)Session["Usuario"];
                string rol = usuario.Rol.ToUpper();
                ReparacionNegocio negocio = new ReparacionNegocio();
                List<Reparacion> lista;

                if (rol == "TECNICO")
                {
                    lista = negocio.listarPorEmpleado(usuario.Legajo);
                }
                else
                {
                    // ADMIN y RECEPCIONISTA ven todas
                    lista = negocio.listar();
                }



                lblTotal.Text = lista.Select(r => r.Id).Distinct().Count().ToString();
                lblPendientes.Text = lista.Where(r => r.Estado == "Pendiente").Select(r => r.Id).Distinct().Count().ToString();
                lblEnReparacion.Text = lista.Where(r => r.Estado == "En reparacion").Select(r => r.Id).Distinct().Count().ToString();
                lblListas.Text = lista.Where(r => r.Estado == "Listo para retirar" || r.Estado == "Entregado").Select(r => r.Id).Distinct().Count().ToString();
                lblCantidad.Text = lista.Select(r => r.Id).Distinct().Count() + " reparaciones";

                gvReparaciones.DataKeyNames= new string[] { "Id" };
                gvReparaciones.DataSource = lista;
                gvReparaciones.DataBind();
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
                
            }
        }


        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarReparaciones();
        }

        protected void ddlCambiarEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DropDownList ddl = (DropDownList)sender;

                GridViewRow fila = (GridViewRow)ddl.NamingContainer;

                int nroReparacion = Convert.ToInt32(gvReparaciones.DataKeys[fila.RowIndex].Value);

                int nuevoEstado = int.Parse(ddl.SelectedValue);

                Response.Redirect("AgregarDetalle.aspx?nroReparacion=" + nroReparacion + "&nuevoEstado=" + nuevoEstado);
            }
            catch (Exception ex)
            {
                //lblError.Text = "Error: " + ex.Message;
                throw ex;
            }
        }

        protected string ObtenerClaseEstado(string estado)
        {
            switch (estado)
            {
                case "Ingresado": return "estado-ingresado";
                case "Diagnóstico": return "estado-diagnostico";
                case "En Reparación": return "estado-reparacion";
                case "Esperando Repuesto": return "estado-repuesto";
                case "Listo": return "estado-listo";
                case "Entregado": return "estado-entregado";
                case "Cobrado": return "estado-cobrado";
                default: return "estado-ingresado";
            }
        }

        protected void gvReparaciones_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvReparaciones.PageIndex = e.NewPageIndex;
            CargarReparaciones();
        }


    }
}