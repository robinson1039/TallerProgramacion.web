using TallerProgramacion.web.Data.Entities;
using TallerProgramacion.web.Services.Abstractions;

namespace TallerProgramacion.web.Services.Implementations
{
    public class EventService : IEventService
    {
        private readonly List<EventModel> _events = new();

        public List<EventModel> GetAll()
        {
            return _events.OrderBy(e => e.Fecha).ThenBy(e => e.Hora).ToList();
        }

        public EventModel GetById(Guid id)
        {
            return _events.FirstOrDefault(e => e.Id == id);
        }

        public void Add(EventModel model)
        {
            _events.Add(model);
        }

        public void Update(EventModel model)
        {
            var existing = GetById(model.Id);
            if (existing != null)
            {
                existing.Titulo = model.Titulo;
                existing.Descripcion = model.Descripcion;
                existing.Fecha = model.Fecha;
                existing.Hora = model.Hora;
                existing.Recordatorio = model.Recordatorio;
            }
        }

        public void Delete(Guid id)
        {
            var existing = GetById(id);
            if (existing != null)
                _events.Remove(existing);
        }
    }
}
