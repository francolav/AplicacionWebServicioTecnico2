using Acceso_a_Datos;
using Dominio;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace Negocio
{
    public class UsuarioNegocio
    {
        public Usuario login(string usuario, string contrasena)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta(@"
                    SELECT U.IdUsuario, U.Legajo, U.Usuario, U.ContrasenaHash, U.Salt, U.Activo,
                           E.Nombre, E.Apellido, R.Nombre AS Rol
                    FROM Usuarios U
                    INNER JOIN Empleado E ON E.Legajo = U.Legajo
                    INNER JOIN Roles R ON R.IdRol = E.IdRol
                    WHERE U.Usuario = @Usuario AND U.Activo = 1 AND E.eliminado = 0");
                datos.setearParametro("@Usuario", usuario);
                datos.ejecutarConsulta();

                if (datos.Lector.Read())
                {
                    byte[] hashGuardado = (byte[])datos.Lector["ContrasenaHash"];
                    byte[] salt = (byte[])datos.Lector["Salt"];

                    if (VerificarContrasena(contrasena, salt, hashGuardado))
                    {
                        Usuario u = new Usuario();
                        u.IdUsuario = (int)datos.Lector["IdUsuario"];
                        u.Legajo = (string)datos.Lector["Legajo"];
                        u.NombreUsuario = (string)datos.Lector["Usuario"];
                        u.Rol = (string)datos.Lector["Rol"];
                        u.NombreCompleto = (string)datos.Lector["Apellido"] + ", " + (string)datos.Lector["Nombre"];
                        u.Activo = (bool)datos.Lector["Activo"];
                        return u;
                    }
                }
                return null;
            }
            catch (Exception ex) { throw ex; }
            finally { datos.cerrarConexion(); }
        }

        private byte[] Hashear(string contrasena, byte[] salt)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(contrasena, salt, 10000, HashAlgorithmName.SHA512))
            {
                return pbkdf2.GetBytes(64);
            }
        }

        private bool VerificarContrasena(string contrasena, byte[] salt, byte[] hashGuardado)
        {
            byte[] hashNuevo = Hashear(contrasena, salt);

            // Comparación manual en tiempo constante (para .NET Framework)
            // No usamos CryptographicOperations porque no existe en .NET Framework
            if (hashNuevo.Length != hashGuardado.Length)
                return false;

            int diferencia = 0;
            for (int i = 0; i < hashNuevo.Length; i++)
            {
                diferencia |= hashNuevo[i] ^ hashGuardado[i];
            }
            return diferencia == 0;
        }

        public bool existeAlgunUsuario()
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("SELECT COUNT(*) FROM Usuarios");
                datos.ejecutarConsulta();
                if (datos.Lector.Read())
                {
                    return (int)datos.Lector[0] > 0;
                }
                return false;
            }
            catch (Exception ex) { throw ex; }
            finally { datos.cerrarConexion(); }
        }

        // Empleados que todavía no tienen usuario, para el dropdown
        public List<Empleado> listarEmpleadosSinUsuario()
        {
            List<Empleado> lista = new List<Empleado>();
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta(@"
            SELECT E.Legajo, E.Nombre, E.Apellido, E.IdRol, R.Nombre AS Rol
            FROM Empleado E
            INNER JOIN Roles R ON R.IdRol = E.IdRol
            LEFT JOIN Usuarios U ON U.Legajo = E.Legajo
            WHERE E.eliminado = 0 AND U.IdUsuario IS NULL
            ORDER BY E.Apellido");
                datos.ejecutarConsulta();
                while (datos.Lector.Read())
                {
                    Empleado aux = new Empleado();
                    aux.Legajo = (string)datos.Lector["Legajo"];
                    aux.Nombre = (string)datos.Lector["Nombre"];
                    aux.Apellido = (string)datos.Lector["Apellido"];
                    aux.IdRol = (int)datos.Lector["IdRol"];
                    aux.Rol = (string)datos.Lector["Rol"];
                    lista.Add(aux);
                }
                return lista;
            }
            catch (Exception ex) { throw ex; }
            finally { datos.cerrarConexion(); }
        }

        // Crear usuario con hash + salt
        public void crearUsuario(string legajo, string usuario, string contrasena)
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            byte[] hash;
            using (var pbkdf2 = new Rfc2898DeriveBytes(contrasena, salt, 10000, HashAlgorithmName.SHA512))
            {
                hash = pbkdf2.GetBytes(64);
            }

            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("INSERT INTO Usuarios (Legajo, Usuario, ContrasenaHash, Salt, Activo) VALUES (@Legajo, @Usuario, @Hash, @Salt, 1)");
                datos.setearParametro("@Legajo", legajo);
                datos.setearParametro("@Usuario", usuario);
                datos.setearParametro("@Hash", hash);
                datos.setearParametro("@Salt", salt);
                datos.ejecutarAccion();
            }
            catch (Exception ex) { throw ex; }
            finally { datos.cerrarConexion(); }
        }
    }
}