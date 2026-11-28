using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LibroTrueque.Modelos;

namespace LibroTrueque.Datos
{
    public class IntercambioDatos
    {
        public void Proponer(int libroPropio, int libroAjeno, int proponente, int receptor)
        {
            using (var cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                var cmd = new SqlCommand(
                    "INSERT INTO Intercambios (libro_propio_id, libro_ajeno_id, proponente_id, receptor_id) " +
                    "VALUES (@lp, @la, @p, @r)", cn);
                cmd.Parameters.AddWithValue("@lp", libroPropio);
                cmd.Parameters.AddWithValue("@la", libroAjeno);
                cmd.Parameters.AddWithValue("@p", proponente);
                cmd.Parameters.AddWithValue("@r", receptor);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Intercambio> Listar(int usuarioId, bool recibidos)
        {
            var lista = new List<Intercambio>();
            using (var cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                var sql = @"SELECT i.id, i.estado, i.fecha, lp.titulo, la.titulo,
                                   up.nombre, ur.nombre, up.telefono, ur.telefono
                            FROM Intercambios i
                            JOIN Libros lp ON lp.id = i.libro_propio_id
                            JOIN Libros la ON la.id = i.libro_ajeno_id
                            JOIN Usuarios up ON up.id = i.proponente_id
                            JOIN Usuarios ur ON ur.id = i.receptor_id
                            WHERE i." + (recibidos ? "receptor_id" : "proponente_id") +
                            " = @u ORDER BY i.fecha DESC";
                var cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@u", usuarioId);
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        lista.Add(new Intercambio
                        {
                            Id = rd.GetInt32(0),
                            Estado = rd.GetString(1),
                            Fecha = rd.GetDateTime(2),
                            TituloPropio = rd.GetString(3),
                            TituloAjeno = rd.GetString(4),
                            NombreProponente = rd.GetString(5),
                            NombreReceptor = rd.GetString(6),
                            TelProponente = rd.GetString(7),
                            TelReceptor = rd.GetString(8)
                        });
                    }
                }
            }
            return lista;
        }

        public void Responder(int intercambioId, int receptorId, bool aceptar)
        {
            using (var cn = new SqlConnection(Conexion.Cadena))
            {
                cn.Open();
                using (var tx = cn.BeginTransaction())
                {
                    var cmd = new SqlCommand(
                        "UPDATE Intercambios SET estado=@e WHERE id=@id AND receptor_id=@r " +
                        "AND estado='pendiente'", cn, tx);
                    cmd.Parameters.AddWithValue("@e", aceptar ? "aceptado" : "rechazado");
                    cmd.Parameters.AddWithValue("@id", intercambioId);
                    cmd.Parameters.AddWithValue("@r", receptorId);
                    cmd.ExecuteNonQuery();

                    if (aceptar)
                    {
                        var cmd2 = new SqlCommand(
                            "UPDATE Libros SET disponible=0 WHERE id IN " +
                            "(SELECT libro_propio_id FROM Intercambios WHERE id=@id " +
                            " UNION SELECT libro_ajeno_id FROM Intercambios WHERE id=@id)", cn, tx);
                        cmd2.Parameters.AddWithValue("@id", intercambioId);
                        cmd2.ExecuteNonQuery();
                    }
                    tx.Commit();
                }
            }
        }
    }
}
