using System;
using System.Collections.Generic;

namespace Garage_Data
{
    public static class EventoCollection
    {
        private static List<EventoEntity> _lista;

        static EventoCollection()
        {
           
            _lista = new List<EventoEntity>()
            {
                new EventoEntity
                {
                    Id = 1,
                    Nombre = "Concierto de Rock",
                    Fecha = new DateTime(2025, 1, 15),
                    Capacidad = 5000,
                    Tipo = "Concierto",
                    Descripcion = "Una noche increíble de rock en vivo."
                },
                new EventoEntity
                {
                    Id = 2,
                    Nombre = "Exposición de Autos",
                    Fecha = new DateTime(2025, 2, 10),
                    Capacidad = 200,
                    Tipo = "Exposición",
                    Descripcion = "Los mejores autos deportivos del año."
                }
            };
        }

        public static void Add(EventoEntity evento)
        {
            _lista.Add(evento);
        }

        public static EventoEntity Get(int id)
        {
            return _lista.Find(e => e.Id == id);
        }

        public static List<EventoEntity> GetAll()
        {
            return _lista;
        }
    }
}
