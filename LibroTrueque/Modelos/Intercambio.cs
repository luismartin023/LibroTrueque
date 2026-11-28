using System;

namespace LibroTrueque.Modelos
{
    public class Intercambio
    {
        public int Id { get; set; }
        public string Estado { get; set; }
        public DateTime Fecha { get; set; }
        public string TituloPropio { get; set; }    // el que ofrece el proponente
        public string TituloAjeno { get; set; }     // el que quiere a cambio
        public string NombreProponente { get; set; }
        public string NombreReceptor { get; set; }
        public string TelProponente { get; set; }
        public string TelReceptor { get; set; }
    }
}
