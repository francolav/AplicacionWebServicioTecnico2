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
    public partial class Clientes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                cargarClientes();
                lbBusqueda.Visible = false;
            }
        }

        protected string ClaseEstado(object estado)
        {
            if (estado == null) return "estado-ingresado";
            string e = estado.ToString().Trim();
            switch (e)
            {
                case "Pendiente": return "estado-ingresado";
                case "En proceso": return "estado-reparacion";
                case "Listo para retirar": return "estado-listo";
                case "Entregado": return "estado-entregado";
                default: return "estado-ingresado";
            }
        }

        protected void btnGuardarCliente_Click(object sender, EventArgs e)
        {
            // Aquí puedes agregar la lógica para guardar el cliente en la base de datos
            Cliente nuevoCliente = new Cliente();
            nuevoCliente.cuit = txtCuit.Text;
            nuevoCliente.Nombre = txtNombre.Text;
            nuevoCliente.Apellido = txtApellido.Text;
            nuevoCliente.Email = txtEmail.Text;
            nuevoCliente.Telefono = txtTelefono.Text;
            nuevoCliente.Direccion = txtDireccion.Text;
            nuevoCliente.TipoCliente = int.Parse(ddlTipoCliente.Text);

            ClienteNegocio negocioCliente = new ClienteNegocio();
            try
            {

                negocioCliente.Agregar(nuevoCliente);
                Response.Redirect("Clientes.aspx");
            }
            catch (Exception ex)
            {

                throw ex;
            }


        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {


                ClienteNegocio negocio = new ClienteNegocio();
                gvBusqueda.DataSource = negocio.ReporteHistorialCliente(int.Parse(txtBuscarHistorial.Text));

                gvBusqueda.DataBind();

                if (gvBusqueda.Rows.Count == 0)
                {
                    lbBusqueda.Text = "Sin Coincidencias";
                    lbBusqueda.Visible = true;
                } else
                {
                    lbBusqueda.Text = "";
                    lbBusqueda.Visible = false;
                }
                
                

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscarHistorial.Text = "";
            lbBusqueda.Text = "";
            gvBusqueda.DataSource = null;
            gvBusqueda.DataBind();
        }

        protected void cargarClientes()
        {

            List<Cliente> clientes = new List<Cliente>();
            ClienteNegocio negocioCLiente = new ClienteNegocio();
            clientes = negocioCLiente.Listar();
            gvClientes.DataSource = clientes;
            gvClientes.DataBind();
        }
    }

}