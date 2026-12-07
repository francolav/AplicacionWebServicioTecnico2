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
    public class EmpleadoNegocio
    {
        public List<Empleado> listar()
        {
            List<Empleado> lista = new List<Empleado>();
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("SELECT Legajo, E.Nombre, Apellido, R.IdRol as IdRol, R.Nombre as Rol FROM Empleado as E  inner join Roles as R on E.idRol = R.IdRol where E.eliminado = 0 ORDER BY Apellido\r\n");
                datos.ejecutarConsulta();
                while (datos.Lector.Read())
                {
                    Empleado aux = new Empleado();
                    aux.Legajo = (string)datos.Lector["Legajo"];
                    aux.Nombre = (string)datos.Lector["Nombre"];
                    aux.Apellido = (string)datos.Lector["Apellido"];
                    aux.IdRol = datos.Lector["IdRol"] == DBNull.Value ? 0 : (int)datos.Lector["IdRol"];
                    aux.Rol = (string)datos.Lector["Rol"];
                    lista.Add(aux);
                }
                return lista;
            }
            catch (Exception ex) { throw ex; }
            finally { datos.cerrarConexion(); }
        }

        public void agregar(Empleado nuevo)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("INSERT INTO Empleado (Nombre, Apellido, IdRol) VALUES (@Nombre, @Apellido, @IdRol)");
                datos.setearParametro("@Nombre", nuevo.Nombre);
                datos.setearParametro("@Apellido", nuevo.Apellido);
                datos.setearParametro("@IdRol", nuevo.IdRol);
                datos.ejecutarAccion();
            }
            catch (Exception ex) { throw ex; }
            finally { datos.cerrarConexion(); }
        }

        public DataTable VistaTecnicosEficiencia()
        {
            AccesoDatos datos = new AccesoDatos();
            DataTable dt = new DataTable();
            try
            {
                datos.setearConsulta("select Legajo, Tecnico, ReparacionesEnCurso, ReparacionesFinalizadas, TotalAsignadas from VW_RendimientoTecnicos ");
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