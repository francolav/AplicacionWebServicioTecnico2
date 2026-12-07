using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Reparacion
    {
        public int Id { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime? FechaEntrega { get; set; }
        public string Estado { get; set; }
        public string DetalleReparacion { get; set; }
        public decimal Costo { get; set; }
  
        public Equipo Equipo { get; set; }
        public Empleado Empleado { get; set; }

        // Para GridView
        public string EquipoInfo { get { return Equipo != null ? Equipo.EquipoInfo : ""; } }
        
        public string EmpleadoNombre { get { return Empleado != null ? Empleado.NombreCompleto : ""; } }
        
    }
}
