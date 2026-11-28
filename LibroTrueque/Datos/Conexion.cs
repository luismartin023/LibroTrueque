using System;
using System.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace LibroTrueque.Datos
{
    public static class Conexion
    {
        public static string Cadena
        {
            get { return ConfigurationManager.ConnectionStrings["LibroTrueque"].ConnectionString; }
        }

        public static string Hash(string texto)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(texto));
                var sb = new StringBuilder();
                foreach (var b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
