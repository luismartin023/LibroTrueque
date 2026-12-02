using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LibroTrueque.Modelos;

namespace LibroTrueque.Datos
{
    public class LibroDatos
    {
        public List<Libro> Buscar(string q, int? excluirUsuario)
        {
            var lista = new List<Libro>();
            using (var cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                var sql = "SELECT l.id, l.usuario_id, l.titulo, l.autor, l.grado, l.condicion, " +
                          "l.disponible, l.buscado, u.nombre FROM Libros l JOIN Usuarios u ON u.id=l.usuario_id " +
                          "WHERE l.disponible=1 AND l.buscado=0";
                if (!string.IsNullOrWhiteSpace(q))
                    sql += " AND (l.titulo LIKE @q OR l.autor LIKE @q OR l.grado LIKE @q)";
                if (excluirUsuario.HasValue)
                    sql += " AND l.usuario_id <> @x";
                sql += " ORDER BY l.titulo";
                var cmd = new SqlCommand(sql, cn);
                if (!string.IsNullOrWhiteSpace(q))
                    cmd.Parameters.AddWithValue("@q", "%" + q + "%");
                if (excluirUsuario.HasValue)
                    cmd.Parameters.AddWithValue("@x", excluirUsuario.Value);
                using (var rd = cmd.ExecuteReader())
                    while (rd.Read()) lista.Add(Leer(rd));
            }
            return lista;
        }

        public List<Libro> DeUsuario(int usuarioId, bool soloDisponibles)
        {
            var lista = new List<Libro>();
            using (var cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                var sql = "SELECT l.id, l.usuario_id, l.titulo, l.autor, l.grado, l.condicion, " +
                          "l.disponible, l.buscado, u.nombre FROM Libros l JOIN Usuarios u ON u.id=l.usuario_id " +
                          "WHERE l.usuario_id=@u" + (soloDisponibles ? " AND l.disponible=1 AND l.buscado=0" : "") +
                          " ORDER BY l.titulo";
                var cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@u", usuarioId);
                using (var rd = cmd.ExecuteReader())
                    while (rd.Read()) lista.Add(Leer(rd));
            }
            return lista;
        }

        public Libro Obtener(int id)
        {
            using (var cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                var cmd = new SqlCommand(
                    "SELECT l.id, l.usuario_id, l.titulo, l.autor, l.grado, l.condicion, " +
                    "l.disponible, l.buscado, u.nombre FROM Libros l JOIN Usuarios u ON u.id=l.usuario_id " +
                    "WHERE l.id=@id", cn);
                cmd.Parameters.AddWithValue("@id", id);
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return null;
                    return Leer(rd);
                }
            }
        }

        private static Libro Leer(SqlDataReader rd)
        {
            return new Libro
            {
                Id = rd.GetInt32(0),
                UsuarioId = rd.GetInt32(1),
                Titulo = rd.GetString(2),
                Autor = rd.GetString(3),
                Grado = rd.GetString(4),
                Condicion = rd.GetString(5),
                Disponible = rd.GetBoolean(6),
                Buscado = rd.GetBoolean(7),
                NombreDueno = rd.GetString(8)
            };
        }

        public void Guardar(int? id, int usuarioId, string titulo, string autor,
                            string grado, string condicion, bool buscado)
        {
            using (var cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                SqlCommand cmd;
                if (id.HasValue)
                {
                    cmd = new SqlCommand(
                        "UPDATE Libros SET titulo=@t, autor=@a, grado=@g, condicion=@c, buscado=@b " +
                        "WHERE id=@id AND usuario_id=@u", cn);
                    cmd.Parameters.AddWithValue("@id", id.Value);
                }
                else
                {
                    cmd = new SqlCommand(
                        "INSERT INTO Libros (usuario_id, titulo, autor, grado, condicion, buscado) " +
                        "VALUES (@u, @t, @a, @g, @c, @b)", cn);
                }
                cmd.Parameters.AddWithValue("@u", usuarioId);
                cmd.Parameters.AddWithValue("@t", titulo);
                cmd.Parameters.AddWithValue("@a", autor);
                cmd.Parameters.AddWithValue("@g", grado);
                cmd.Parameters.AddWithValue("@c", condicion);
                cmd.Parameters.AddWithValue("@b", buscado);
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id, int usuarioId)
        {
            using (var cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                var cmd = new SqlCommand(
                    "DELETE FROM Libros WHERE id=@id AND usuario_id=@u", cn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@u", usuarioId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
