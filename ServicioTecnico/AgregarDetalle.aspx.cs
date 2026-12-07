using Dominio;
using Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ServicioTecnico
{
    public partial class AgregarDetalle : System.Web.UI.Page
    {

        ReparacionNegocio negocio = new ReparacionNegocio();
        Reparacion rep = new Reparacion();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {


                string nroReparacionQuery = Request.QueryString["nroReparacion"];
                string nuevoEstado;
                switch (Request.QueryString["nuevoEstado"])
                {
                    case "1":
                        nuevoEstado = "Pendiente";
                        break;
                    case "2":
                        nuevoEstado = "En reparacion";
                        break;
                    case "3":
                        nuevoEstado = "Listo para retirar";
                        break;
                    case "4":
                        nuevoEstado = "Entregado";
                        break;
                    default:
                        nuevoEstado = "";
                        break;
                }

                if (string.IsNullOrEmpty(nroReparacionQuery))

                {
                    Response.Redirect("MisReparaciones.aspx");
                }



                int nroReparacion = int.Parse(nroReparacionQuery);
                txtId.Text = nroReparacion.ToString();
                txtNuevoEstado.Text = nuevoEstado;

                // Busco la reparación para mostrar el estado actual
                ReparacionNegocio negocio = new ReparacionNegocio();
                rep = negocio.listarXReparacion(nroReparacion);
                if (rep.Estado == nuevoEstado)
                {
                    lblError.Text = "El estado de la reparación ya es el seleccionado.";
                    lblError.Visible = true;
                    btnGuardar.Enabled = false;
                }
                if (rep != null)
                {
                    txtEstadoActual.Text = rep.Estado;
                }
                else
                {
                    lblError.Text = "No se encontró la reparación.";
                    lblError.Visible = true;
                    btnGuardar.Enabled = false;
                }

            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                int nroReparacion = int.Parse(Request.QueryString["nroReparacion"]);
                string nuevoEstado;
                switch (Request.QueryString["nuevoEstado"])
                {
                    case "1":
                        nuevoEstado = "Pendiente";
                        break;
                    case "2":
                        nuevoEstado = "En reparacion";
                        break;
                    case "3":
                        nuevoEstado = "Listo para retirar";
                        break;
                    case "4":
                        nuevoEstado = "Entregado";
                        break;
                    default:
                        nuevoEstado = "";
                        break;
                }
                string detalle = txtDetalle.Text.Trim();
                decimal importe = decimal.Parse(txtImporte.Text);

                ReparacionNegocio negocio = new ReparacionNegocio();

                negocio.AgregarDetalleYActualizarEstado(nroReparacion, detalle, importe, nuevoEstado); 

                Response.Redirect("MisReparaciones.aspx", false);
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
                lblError.Visible = true;
            }
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("MisReparaciones.aspx", false);
        }

    }
}