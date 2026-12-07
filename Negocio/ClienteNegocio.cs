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
    public class ClienteNegocio
    {
        public List<Cliente> Listar()
        {
            List<Cliente> lista = new List<Cliente>();
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("select idCliente, cuit, nombre, apellido, telefono, email, direccion, tipoCliente from cliente where eliminado = 0;");
                datos.ejecutarConsulta();
                while (datos.Lector.Read())
                {
                    Cliente aux = new Cliente();
                    
                    aux.Id = (int)datos.Lector["idCliente"];
                    aux.cuit = (string)datos.Lector["cuit"];
                    aux.Nombre = (string)datos.Lector["nombre"];
                    aux.Apellido = (string)datos.Lector["apellido"];
                    if (!(datos.Lector["telefono"] is DBNull)) aux.Telefono = (string)datos.Lector["telefono"];
                    if (!(datos.Lector["email"] is DBNull)) aux.Email = (string)datos.Lector["email"];
                    if (!(datos.Lector["direccion"] is DBNull)) aux.Direccion = (string)datos.Lector["direccion"];
                    aux.TipoCliente = (int)datos.Lector["tipoCliente"];
                    lista.Add(aux);
                }
                return lista;
            }
            catch (Exception ex) { throw ex; }
            finally { datos.cerrarConexion(); }
        }

        public void Agregar(Cliente nuevo)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("INSERT INTO Cliente (Cuit, Nombre, Apellido, Telefono, Email, Direccion, tipoCliente) VALUES (@Cuit, @Nombre, @Apellido, @Telefono, @Email, @Direccion, @tipoCliente)");
                datos.setearParametro("@Cuit", nuevo.cuit);
                datos.setearParametro("@Nombre", nuevo.Nombre);
                datos.setearParametro("@Apellido", nuevo.Apellido);
                datos.setearParametro("@Telefono", nuevo.Telefono);
                datos.setearParametro("@Email", nuevo.Email);
                datos.setearParametro("@Direccion", nuevo.Direccion);
                datos.setearParametro("@tipoCliente", nuevo.TipoCliente);
                datos.ejecutarAccion();
            }
            catch (Exception ex) { throw ex; }
            finally { datos.cerrarConexion(); }

        }

        public DataTable ReporteHistorialCliente(int idCliente)
        {
            AccesoDatos datos = new AccesoDatos();
            DataTable dt = new DataTable();
            try
            {
                datos.setearConsulta("EXEC sp_ReporteHistorialCliente @idCliente");
                datos.setearParametro("@idCliente", idCliente);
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
    }
}
