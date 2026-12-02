using System;

namespace LibroTrueque.Modelos
{
    public class Intercambio
    {
        public int Id { get; set; }
        public string Estado { get; set; }
        public DateTime Fecha { get; set; }
        public string TituloPropio { get; set; }
        public string TituloAjeno { get; set; }
        public string NombreProponente { get; set; }
        public string NombreReceptor { get; set; }
        public string TelProponente { get; set; }
        public string TelReceptor { get; set; }
    }
}
