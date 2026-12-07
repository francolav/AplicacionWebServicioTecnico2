using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class TrabajoPendiente
    {
        public string Apellido_nombre_Cliente { get; set; }
        public string Marca { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaIngreso { get; set; }
        public string Tecnico { get; set; }
        public string estado { get; set; }
    }
}
