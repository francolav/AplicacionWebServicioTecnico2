using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Legajo { get; set; }
        public string NombreUsuario { get; set; }
        public string Rol { get; set; } // Lo traemos del JOIN con Roles
        public string NombreCompleto { get; set; }
        public bool Activo { get; set; }
    }
}
