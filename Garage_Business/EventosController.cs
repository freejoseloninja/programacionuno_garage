using System.Collections.Generic;
using System.Linq;
using Garage_Data;

namespace Garage_Business
{
    public class EventosController
    {
        public List<EventoEntity> GetEventos()
        {
            return EventoCollection.GetAll();
        }

      
        public EventoEntity GetEvento(int id)
        {
            return EventoCollection.Get(id);
        }
    }
}
