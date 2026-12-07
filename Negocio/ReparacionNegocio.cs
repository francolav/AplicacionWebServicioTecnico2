using Acceso_a_Datos;
using Dominio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Negocio
{
    public class ReparacionNegocio
    {
        public void agregar(Reparacion nueva)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("INSERT INTO Reparacion (Estado, DetalleReparacion, Costo, EquipoId, EmpleadoId, FechaIngreso) VALUES (@Estado, @Detalle, @Costo, @EquipoId, @EmpleadoId, GETDATE())");
                datos.setearParametro("@Estado", nueva.Estado);
                datos.setearParametro("@Detalle", nueva.DetalleReparacion);
                datos.setearParametro("@Costo", nueva.Costo);
                datos.setearParametro("@EquipoId", nueva.Equipo.NroEquipo);
                datos.setearParametro("@EmpleadoId", nueva.Empleado.Legajo);
                datos.ejecutarAccion();
            }
            catch (Exception ex) { throw ex; }
            finally { datos.cerrarConexion(); }
        }


        public void registrarOrdenReparacion(int nroEquipo, string legajo, string detalleFalla, int importe)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearProcedimiento("sp_RegistrarOrdenReparacion");
                datos.setearParametro("@nroEquipo", nroEquipo);
                datos.setearParametro("@legajo", legajo);
                datos.setearParametro("@detalleFalla", detalleFalla);
                datos.setearParametro("@importe", importe);
                datos.ejecutarAccion();
            }
            catch (Exception ex) { throw ex; }
            finally { datos.cerrarConexion(); }
        }




        public List<TrabajoPendiente> listarTrabajosPendientes()
        {
            List<TrabajoPendiente> lista = new List<TrabajoPendiente>();
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("SELECT Apellido_nombre_Cliente, Marca, Descripcion, FechaIngreso, Tecnico, estado FROM VW_TrabajosPendientes ORDER BY FechaIngreso DESC");
                datos.ejecutarConsulta();
                while (datos.Lector.Read())
                {
                    TrabajoPendiente aux = new TrabajoPendiente();
                    if (!(datos.Lector["Apellido_nombre_Cliente"] is DBNull)) aux.Apellido_nombre_Cliente = (string)datos.Lector["Apellido_nombre_Cliente"];
                    if (!(datos.Lector["Marca"] is DBNull)) aux.Marca = (string)datos.Lector["Marca"];
                    if (!(datos.Lector["Descripcion"] is DBNull)) aux.Descripcion = (string)datos.Lector["Descripcion"];
                    if (!(datos.Lector["FechaIngreso"] is DBNull)) aux.FechaIngreso = (DateTime)datos.Lector["FechaIngreso"];
                    if (!(datos.Lector["Tecnico"] is DBNull)) aux.Tecnico = (string)datos.Lector["Tecnico"];
                    if (!(datos.Lector["estado"] is DBNull)) aux.estado = (string)datos.Lector["estado"];
                    lista.Add(aux);
                }
                return lista;
            }
            catch (Exception ex) { throw ex; }
            finally { datos.cerrarConexion(); }
        }


        public DataTable VistaReparaciones()
        {
            AccesoDatos datos = new AccesoDatos();
            DataTable dt = new DataTable();
            try
            {
                datos.setearConsulta("SELECT NroOrden, CuitCliente,Cliente, TipoEquipo, Marca, Equipo, Tecnico, FechaIngreso, FechaEntrega, EstadoActual, ImporteTotal from vw_ResumenReparaciones");
               
                datos.ejecutarConsulta();
                dt.Load(datos.Lector);

                return dt;


            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {

                datos.cerrarConexion();
            }   
        }


        public List<Reparacion> listar()
        {
            List<Reparacion> lista = new List<Reparacion>();
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("Select nroReparacion, nombreTipo, marca, descripcion, fechaIngreso, fechaEntrega, estado, EmpApellido, EmpNombre, EmpLegajo, detalleReparacion, importeTotal, nroEquipo from VW_DetallesReparaciones order by nroReparacion");
                datos.ejecutarConsulta();
                while (datos.Lector.Read())
                {
                    Reparacion aux = new Reparacion();
                    aux.Id = (int)datos.Lector["nroReparacion"];
                    if (!(datos.Lector["fechaIngreso"] is DBNull)) aux.FechaIngreso = (DateTime)datos.Lector["fechaIngreso"];
                    if (!(datos.Lector["fechaEntrega"] is DBNull)) { aux.FechaEntrega = (DateTime)datos.Lector["fechaEntrega"]; } else { aux.FechaEntrega = null; }
                    if (!(datos.Lector["estado"] is DBNull)) aux.Estado = (string)datos.Lector["estado"];
                    if (!(datos.Lector["detalleReparacion"] is DBNull)) aux.DetalleReparacion = (string)datos.Lector["detalleReparacion"];
                    if (!(datos.Lector["importeTotal"] is DBNull)) aux.Costo = Convert.ToDecimal(datos.Lector["importeTotal"]);

                    // Equipo
                    aux.Equipo = new Equipo();
                    aux.Equipo.NroEquipo = (int)datos.Lector["NroEquipo"];
                    if (!(datos.Lector["Marca"] is DBNull)) aux.Equipo.Marca = (string)datos.Lector["Marca"];
                    if (!(datos.Lector["descripcion"] is DBNull)) aux.Equipo.Descripcion = (string)datos.Lector["descripcion"];
                    if (!(datos.Lector["nombreTipo"] is DBNull)) aux.Equipo.TipoDescripcion = (string)datos.Lector["nombreTipo"];


                    // Empleado
                    aux.Empleado = new Empleado();
                    if (!(datos.Lector["EmpNombre"] is DBNull)) aux.Empleado.Nombre = (string)datos.Lector["EmpNombre"];
                    if (!(datos.Lector["EmpApellido"] is DBNull)) aux.Empleado.Apellido = (string)datos.Lector["EmpApellido"];
                    if (!(datos.Lector["EmpLegajo"] is DBNull)) aux.Empleado.Legajo = (string)datos.Lector["EmpLegajo"];

                    lista.Add(aux);
                }
                return lista;
            }
            catch (Exception ex) { throw ex; }
            finally { datos.cerrarConexion(); }
        }

        

        public Reparacion listarXReparacion(int nroReparacion)
        {
            Reparacion rep = new Reparacion();
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("select  case estado WHEN 1 THEN 'Pendiente' WHEN 2 THEN 'En reparacion'  WHEN 3 THEN 'Listo para entrega' WHEN 4 THEN 'Entregado' end as Estado, nroEquipo, nroReparacion, legajo, fechaIngreso, fechaEntrega from Reparacion where nroReparacion =  @NroReparacion");
                datos.setearParametro("@NroReparacion", nroReparacion);
                datos.ejecutarConsulta();
                while (datos.Lector.Read())
                {

                    rep.Id = (int)datos.Lector["nroReparacion"];
                    if (!(datos.Lector["fechaIngreso"] is DBNull)) rep.FechaIngreso = (DateTime)datos.Lector["fechaIngreso"];
                    if (!(datos.Lector["fechaEntrega"] is DBNull)) { rep.FechaEntrega = (DateTime)datos.Lector["fechaEntrega"]; } else { rep.FechaEntrega = null; }
                    if (!(datos.Lector["estado"] is DBNull)) rep.Estado = (string)datos.Lector["estado"];

                    // Equipo
                    rep.Equipo = new Equipo();
                    rep.Equipo.NroEquipo = (int)datos.Lector["NroEquipo"];


                    // Empleado
                    rep.Empleado = new Empleado();
                    if (!(datos.Lector["legajo"] is DBNull)) rep.Empleado.Legajo = (string)datos.Lector["legajo"];

                }
                  
                return rep;
            }
            catch (Exception ex) { throw ex; }
            finally { datos.cerrarConexion(); }
        }

        public List<Reparacion> listarPorEmpleado(string empleadoLegajo)
        {
            List<Reparacion> lista = new List<Reparacion>();
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("Select nroReparacion, nombreTipo, marca, descripcion, fechaIngreso, fechaEntrega, estado, EmpApellido, EmpNombre, EmpLegajo, detalleReparacion, importeTotal, nroEquipo from VW_DetallesReparaciones where EmpLegajo = @EmpleadoLegajo order by nroReparacion");
                datos.setearParametro("@EmpleadoLegajo", empleadoLegajo);
                datos.ejecutarConsulta();
                while (datos.Lector.Read())
                {
                    Reparacion aux = new Reparacion();
                    aux.Id = (int)datos.Lector["nroReparacion"];
                    if (!(datos.Lector["fechaIngreso"] is DBNull)) aux.FechaIngreso = (DateTime)datos.Lector["fechaIngreso"];
                    if (!(datos.Lector["fechaEntrega"] is DBNull)) { aux.FechaEntrega = (DateTime)datos.Lector["fechaEntrega"]; } else { aux.FechaEntrega = null; }
                    if (!(datos.Lector["estado"] is DBNull)) aux.Estado = (string)datos.Lector["estado"];
                    if (!(datos.Lector["detalleReparacion"] is DBNull)) aux.DetalleReparacion = (string)datos.Lector["detalleReparacion"];
                    if (!(datos.Lector["importeTotal"] is DBNull)) aux.Costo = Convert.ToDecimal(datos.Lector["importeTotal"]);

                    // Equipo
                    aux.Equipo = new Equipo();
                    aux.Equipo.NroEquipo = (int)datos.Lector["NroEquipo"];
                    if (!(datos.Lector["Marca"] is DBNull)) aux.Equipo.Marca = (string)datos.Lector["Marca"];
                    if (!(datos.Lector["descripcion"] is DBNull)) aux.Equipo.Descripcion = (string)datos.Lector["descripcion"];
                    if (!(datos.Lector["nombreTipo"] is DBNull)) aux.Equipo.TipoDescripcion = (string)datos.Lector["nombreTipo"];


                    // Empleado
                    aux.Empleado = new Empleado();
                    if (!(datos.Lector["EmpNombre"] is DBNull)) aux.Empleado.Nombre = (string)datos.Lector["EmpNombre"];
                    if (!(datos.Lector["EmpApellido"] is DBNull)) aux.Empleado.Apellido = (string)datos.Lector["EmpApellido"];
                    if (!(datos.Lector["EmpLegajo"] is DBNull)) aux.Empleado.Legajo = (string)datos.Lector["EmpLegajo"];

                    lista.Add(aux);
                }
                return lista;
            }
            catch (Exception ex) { throw ex; }
            finally { datos.cerrarConexion(); }
        }

        

        public void AgregarDetalleYActualizarEstado(int nroReparacion, string detalle, decimal importe, string nuevoEstado)
        {
            int estado;
            switch (nuevoEstado)
            {
                case "Pendiente":
                    estado = 1;
                    break;
                case "En reparacion":
                    estado = 2;
                    break;
                case "Listo para retirar":
                    estado = 3;
                    break;
                case "Entregado":
                    estado = 4;
                    break;
                default:
                    estado = 0;
                    break;
            }
            if (estado == 0)
            {
                throw new ArgumentException("Estado inválido: " + nuevoEstado);
            }
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearProcedimiento("sp_AgregarDetalleYActualizarEstado");
                datos.setearParametro("@NroReparacion", nroReparacion);
                datos.setearParametro("@Detalle", detalle);
                datos.setearParametro("@Estado", estado);
                datos.setearParametro("@Importe", importe);
                datos.ejecutarAccion();

            }
            catch (Exception ex) { throw ex; }
            finally { datos.cerrarConexion(); }
        }



    }
}

