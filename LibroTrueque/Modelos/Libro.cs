using System;

namespace LibroTrueque.Modelos
{
    public class Libro
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string Grado { get; set; }
        public string Condicion { get; set; }
        public bool Disponible { get; set; }
        public string NombreDueno { get; set; }   // viene del JOIN, no de la tabla
    }
}
