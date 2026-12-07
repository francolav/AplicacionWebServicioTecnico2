using Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ServicioTecnico
{
    public partial class Reparaciones : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                ReparacionNegocio negocio = new ReparacionNegocio();
                gvReparaciones.DataSource = negocio.VistaReparaciones();
                gvReparaciones.DataBind();


                EmpleadoNegocio empleadoNegocio = new EmpleadoNegocio();
                gvRendimientoTecnicos.DataSource = empleadoNegocio.VistaTecnicosEficiencia();
                gvRendimientoTecnicos.DataBind();
            }
        }

        protected string ClaseEstado(object estado)
        {
            if (estado == null) return "estado-ingresado";
            string e = estado.ToString().Trim();

            switch (e)
            {
                case "Pendiente":
                    return "estado-ingresado";
                case "En proceso":
                    return "estado-reparacion";
                case "Listo para retirar":
                    return "estado-listo";
                case "Entregado":
                    return "estado-entregado";
                default:
                    return "estado-ingresado";
            }
        }
        protected void btnAsignar_Click(object sender, EventArgs e)
        {
            // Aquí puedes agregar la lógica para asignar la reparación a un técnico

            // Lógica para asignar la reparación
        }


    }
}