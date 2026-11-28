using System;
using System.Data.SqlClient;
using LibroTrueque.Modelos;

namespace LibroTrueque.Datos
{
    public class UsuarioDatos
    {
        public Usuario Validar(string email, string pass)
        {
            using (var cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                var cmd = new SqlCommand(
                    "SELECT id, nombre, email, telefono FROM Usuarios WHERE email=@e AND pass_hash=@h", cn);
                cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@h", Conexion.Hash(pass));
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return null;
                    return new Usuario
                    {
                        Id = rd.GetInt32(0),
                        Nombre = rd.GetString(1),
                        Email = rd.GetString(2),
                        Telefono = rd.GetString(3)
                    };
                }
            }
        }

        public bool ExisteEmail(string email)
        {
            using (var cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                var cmd = new SqlCommand("SELECT COUNT(*) FROM Usuarios WHERE email=@e", cn);
                cmd.Parameters.AddWithValue("@e", email);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public int Insertar(Usuario u, string pass)
        {
            using (var cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                var cmd = new SqlCommand(
                    "INSERT INTO Usuarios (nombre, email, telefono, pass_hash) " +
                    "OUTPUT INSERTED.id VALUES (@n, @e, @t, @h)", cn);
                cmd.Parameters.AddWithValue("@n", u.Nombre);
                cmd.Parameters.AddWithValue("@e", u.Email);
                cmd.Parameters.AddWithValue("@t", u.Telefono);
                cmd.Parameters.AddWithValue("@h", Conexion.Hash(pass));
                return (int)cmd.ExecuteScalar();
            }
        }
    }
}
