using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Negocio;
using Dominio;


namespace ServicioTecnico
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                cargarPendientes();
            }
        }

        protected string ClaseEstado(object estado)
        {
            if (estado == null) return "estado-ingresado";
            string e = estado.ToString().Trim();

            switch (e)
            {
                case "Pendiente":
                    return "estado-ingresado"; // amarillo
                case "En proceso":
                    return "estado-reparacion"; // azul
                case "Listo para retirar":
                    return "estado-listo"; // verde
                case "Entregado":
                    return "estado-entregado"; // gris
                default:
                    return "estado-ingresado";
            }
        }

        private void cargarPendientes()
        {
            ReparacionNegocio negocio = new ReparacionNegocio();
            List<TrabajoPendiente> lista = negocio.listarTrabajosPendientes();

            gvPendientes.DataSource = lista;
            gvPendientes.DataBind();

            // Contadores para las tarjetas
            lblPendientes.Text = lista.Count(x => x.estado == "Pendiente").ToString();
            lblEnProceso.Text = lista.Count(x => x.estado == "En proceso").ToString();
            lblRetiro.Text = lista.Count(x => x.estado == "Listo para retirar").ToString();
            lblTotal.Text = lista.Count.ToString();
        }
    }
}