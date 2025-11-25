using System;

namespace Garage_Data
{
    public class EventoEntity
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public DateTime Fecha { get; set; }
        public int Capacidad { get; set; }
        public string Descripcion { get; set; }
        public string Tipo { get; set; } 
    }
}
