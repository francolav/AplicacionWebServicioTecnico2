using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Equipo
    {
        public int NroEquipo { get; set; }
        public int Tipo { get; set; }
        public string TipoDescripcion { get; set; }
        public string Descripcion { get; set; }
        public string Marca { get; set; }

        public DateTime FechaIngreso { get; set; }

        // Relaciones
        public int ClienteId { get; set; }

        // Para los GridView
        public string EquipoInfo { get { return  Marca + " - " + Descripcion; } }
    }
}
