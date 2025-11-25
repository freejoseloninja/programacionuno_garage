using Garage_Data;
using System.Collections.Generic;
using System.Linq;

namespace Garage_Business
{
    public class ConciertoController
    {
        public List<EventoEntity> GetConciertos()
        {
            return EventoCollection.GetAll()
                .Where(e => e.Tipo == "Concierto")
                .ToList();
        }

        public EventoEntity GetConcierto(int id)
        {
            return EventoCollection.Get(id);
        }
    }
}
