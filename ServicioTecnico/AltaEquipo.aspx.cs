using Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Dominio;

namespace ServicioTecnico
{
    public partial class AltaEquipo : System.Web.UI.Page
    {
        ClienteNegocio clienteNegocio = new ClienteNegocio();
        List<Cliente> clientes = new List<Cliente>();
        EquipoNegocio equipoNegocio = new EquipoNegocio();
        List<Equipo> equipos = new List<Equipo>();
        TipoNegocio tipoNegocio = new TipoNegocio();
        ReparacionNegocio reparacionNegocio = new ReparacionNegocio();
        List<Tipo> tipos = new List<Tipo>();
        Equipo equipoSeleccionado;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                clientes = clienteNegocio.Listar();
                ddlCliente.DataSource = clientes;
                ddlCliente.DataTextField = "NombreCompleto";
                ddlCliente.DataValueField = "Id";
                ddlCliente.DataBind();
                ddlCliente.Items.Insert(0, new ListItem("-- Seleccione un cliente --", "0"));
                ddlCliente.SelectedIndex = 0;

                cargarTipos();
                cargarTecnicos();
                cargarEquiposEnTaller();

            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            equipoSeleccionado = (Equipo)Session["equipoSeleccionado"];

            try
            {

                if (equipoSeleccionado != null)
                {
                    reparacionNegocio.registrarOrdenReparacion(equipoSeleccionado.NroEquipo, ddlTecnico.SelectedValue, txtFalla.Text, int.Parse(txtImporte.Text));

                }
                else
                {
                    Equipo nuevoEquipo = new Equipo();
                    nuevoEquipo.Tipo = int.Parse(ddlTipo.SelectedValue);
                    nuevoEquipo.Marca = txtMarca.Text;
                    nuevoEquipo.Descripcion = txtModelo.Text;


                    nuevoEquipo.ClienteId = int.Parse(ddlCliente.SelectedValue);
                    equipoNegocio.agregar(nuevoEquipo);
                    nuevoEquipo = equipoNegocio.ultimoRegistro();
                    reparacionNegocio.registrarOrdenReparacion(nuevoEquipo.NroEquipo, ddlTecnico.SelectedValue, txtFalla.Text, int.Parse(txtImporte.Text));

                }
                Session["equipoSeleccionado"] = null;
                Response.Redirect("default.aspx");
            }
            catch (Exception ex)
            {

                string mensajeLimpio = ex.Message.Replace("'", "\\'");
                Response.Write($"<script>alert('{mensajeLimpio}');</script>");
            }

        }

        protected void ddlCliente_SelectedIndexChanged(object sender, EventArgs e)
        {

            ddlEquiposCliente.Items.Clear();

            if (ddlCliente.SelectedIndex > 0)
            {
                equipos = equipoNegocio.ListarPorCliente(int.Parse(ddlCliente.SelectedValue));

                if (equipos != null && equipos.Count > 0)
                {
                    ddlEquiposCliente.DataSource = equipos;
                    ddlEquiposCliente.DataTextField = "EquipoInfo";
                    ddlEquiposCliente.DataValueField = "NroEquipo";
                    ddlEquiposCliente.DataBind();

                    ddlEquiposCliente.Items.Insert(0, new ListItem("-- Seleccione un equipo --", "0"));
                    ddlEquiposCliente.Enabled = true;
                }

            }
            else
            {

                ddlEquiposCliente.Items.Insert(0, new ListItem("-- Sin equipos disponibles --", "0"));
                ddlEquiposCliente.SelectedIndex = 0;
                ddlEquiposCliente.Enabled = false;
            }
        }



        protected void ddlEquiposCliente_SelectedIndexChanged(object sender, EventArgs e)
        {


            equipos = equipoNegocio.ListarPorCliente(int.Parse(ddlCliente.SelectedValue));
            equipoSeleccionado = (Equipo)equipos.FirstOrDefault(p => p.NroEquipo == int.Parse(ddlEquiposCliente.SelectedValue));
            if (equipoSeleccionado != null)
            {
                Session["equipoSeleccionado"] = equipoSeleccionado;
                ddlTipo.SelectedValue = equipoSeleccionado.Tipo.ToString();
                txtMarca.Text = equipoSeleccionado.Marca;
                txtModelo.Text = equipoSeleccionado.Descripcion;

                ddlTipo.Enabled = false;
                txtMarca.Enabled = false;
                txtModelo.Enabled = false;
            }
            else
            {
                ddlTipo.SelectedIndex = 0;
                txtMarca.Text = "";
                txtModelo.Text = "";

                ddlTipo.Enabled = true;
                txtMarca.Enabled = true;
                txtModelo.Enabled = true;
                Session["equipoSeleccionado"] = null;

            }





        }


        protected void cargarTipos()
        {
            tipos = tipoNegocio.Listar();
            ddlTipo.DataSource = tipos;
            ddlTipo.DataTextField = "nombreTipo";
            ddlTipo.DataValueField = "tipoEquipo";
            ddlTipo.DataBind();
            ddlTipo.Items.Insert(0, new ListItem("-- Seleccione un tipo de equipo --", ""));
            ddlTipo.SelectedIndex = 0;
        }

        protected void cargarTecnicos()
        {
            EmpleadoNegocio tecnicoNegocio = new EmpleadoNegocio();
            List<Empleado> tecnicos = tecnicoNegocio.listar();
            ddlTecnico.DataSource = tecnicos;
            ddlTecnico.DataTextField = "NombreCompleto";
            ddlTecnico.DataValueField = "Legajo";
            ddlTecnico.DataBind();
            ddlTecnico.Items.Insert(0, new ListItem("-- Seleccione un técnico --", ""));
            ddlTecnico.SelectedIndex = 0;

        }

        protected void cargarEquiposEnTaller()
        {
            gvEquipos.DataSource = equipoNegocio.listarEnTaller();
            gvEquipos.DataBind();

        }
    }
}