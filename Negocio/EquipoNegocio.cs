using Acceso_a_Datos;
using Dominio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class EquipoNegocio
    {
        public List<Equipo> listar()
        {
            List<Equipo> lista = new List<Equipo>();
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("SELECT nroEquipo, idCliente,tipoEquipo, marca, descripcion FROM Equipo where idCliente");
                datos.ejecutarConsulta();
                while (datos.Lector.Read())
                {
                    Equipo aux = new Equipo();
                    
                    aux.NroEquipo = (int)datos.Lector["nroEquipo"];
                    aux.Tipo = (int)datos.Lector["tipoEquipo"];
                    if (!(datos.Lector["marca"] is DBNull)) aux.Marca = (string)datos.Lector["marca"];
                    if (!(datos.Lector["descripcion"] is DBNull)) aux.Descripcion = (string)datos.Lector["descripcion"];
                    //aux.FechaIngreso = (DateTime)datos.Lector["FechaIngreso"];
                    aux.ClienteId = (int)datos.Lector["ClienteId"];
                    lista.Add(aux);
                    lista.Add(aux);
                }
                return lista;
            }
            catch (Exception ex) { throw ex; }
            finally { datos.cerrarConexion(); }
        }

        public List<Equipo> ListarPorCliente (int IdCliente)
        {
            List<Equipo> lista = new List<Equipo>();
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("SELECT nroEquipo, idCliente,tipoEquipo, marca, descripcion FROM Equipo where idCliente = @clienteID");
                datos.setearParametro ("@clienteID", IdCliente);
                datos.ejecutarConsulta();
                while (datos.Lector.Read())
                {
                    Equipo aux = new Equipo();
      
                    aux.NroEquipo = (int)datos.Lector["nroEquipo"];
                    aux.Tipo = (int)datos.Lector["tipoEquipo"];
                    if (!(datos.Lector["marca"] is DBNull)) aux.Marca = (string)datos.Lector["marca"];
                    if (!(datos.Lector["descripcion"] is DBNull)) aux.Descripcion = (string)datos.Lector["descripcion"];

                    //aux.FechaIngreso = (DateTime)datos.Lector["FechaIngreso"];
                    aux.ClienteId = (int)datos.Lector["idCliente"];
                    lista.Add(aux);
                }
                return lista;
            }
            catch (Exception ex) { throw ex; }
            finally { datos.cerrarConexion(); }
        }

        public DataTable listarEnTaller ()
        {
            DataTable dt = new DataTable();
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("select NumeroEquipo, NombreCliente, fechaIngreso, nombreTipo, marca, descripcion, estado from VW_EquiposEnTaller ORDER BY fechaIngreso");
                datos.ejecutarConsulta();
                dt.Load(datos.Lector);

                return dt;
            }
            catch (Exception ex) { throw ex; }
            finally { datos.cerrarConexion(); }
        }

        public void agregar(Equipo nuevo)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("INSERT INTO Equipo (tipoEquipo, Marca, descripcion,  FechaAlta, idCliente) VALUES (@Tipo, @Marca,  @Descripcion,  GETDATE(), @ClienteId)");
                datos.setearParametro("@Tipo", nuevo.Tipo);
                datos.setearParametro("@Marca", nuevo.Marca);
                datos.setearParametro("@Descripcion", nuevo.Descripcion);
                datos.setearParametro("@ClienteId", nuevo.ClienteId);
                datos.ejecutarAccion();
            }
            catch (Exception ex) { throw ex; }
            finally { datos.cerrarConexion(); }
        }

        public Equipo ultimoRegistro()
        {
            Equipo aux = new Equipo();
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("SELECT TOP 1 nroEquipo, idCliente,tipoEquipo, marca, descripcion FROM Equipo ORDER BY nroEquipo DESC");
                datos.ejecutarConsulta();
                while (datos.Lector.Read())
                {
                    aux.NroEquipo = (int)datos.Lector["nroEquipo"];
                    aux.Tipo = (int)datos.Lector["tipoEquipo"];
                    if (!(datos.Lector["marca"] is DBNull)) aux.Marca = (string)datos.Lector["marca"];
                    if (!(datos.Lector["descripcion"] is DBNull)) aux.Descripcion = (string)datos.Lector["descripcion"];
                    //aux.FechaIngreso = (DateTime)datos.Lector["FechaIngreso"];
                    aux.ClienteId = (int)datos.Lector["idCliente"];
                }
                return aux;
            }
            catch (Exception ex) { throw ex; }
            finally { datos.cerrarConexion(); }
        }
    }
}
