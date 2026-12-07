using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Acceso_a_Datos;
using Dominio;

namespace Negocio
{
    public class TipoNegocio
    {
            List<Tipo> lista = new List<Tipo>();
            AccesoDatos datos = new AccesoDatos();
        public List<Tipo> Listar()
        {
            try
            {
                datos.setearConsulta("SELECT tipoEquipo, nombreTipo FROM Tipo");
                datos.ejecutarConsulta();
                while (datos.Lector.Read())
                {
                    Tipo aux = new Tipo();
                    aux.tipoEquipo = (int)datos.Lector["tipoEquipo"];
                    aux.nombreTipo = (string)datos.Lector["nombreTipo"];
                    lista.Add(aux);
                }
                return lista;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally { datos.cerrarConexion(); }
        }
    }
}
