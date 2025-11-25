using Garage_Data;
using System.Collections.Generic;
using System.Linq;

namespace Garage_Business
{
    public class ExposicionController
    {
        public List<EventoEntity> GetExposiciones()
        {
            return EventoCollection.GetAll()
                .Where(e => e.Tipo == "Exposición")
                .ToList();
        }

        public EventoEntity GetExposicion(int id)
        {
            return EventoCollection.Get(id);
        }
    }
}
