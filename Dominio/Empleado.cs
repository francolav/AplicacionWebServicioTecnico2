using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Empleado
    {
        public string Legajo { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }

        // Nuevo diseño profesional
        public int IdRol { get; set; } // 1=RECEPCIONISTA, 2=TECNICO, 3=ADMINISTRACION
        public string Rol { get; set; } // Solo para mostrar, viene del JOIN con Roles

        public string NombreCompleto { get { return Apellido + ", " + Nombre; } }
    }
}