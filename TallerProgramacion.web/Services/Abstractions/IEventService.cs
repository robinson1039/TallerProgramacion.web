using TallerProgramacion.web.Data.Entities;

namespace TallerProgramacion.web.Services.Abstractions
{
    public interface IEventService
    {
        List<EventModel> GetAll();
        EventModel GetById(Guid id);
        void Add(EventModel model);
        void Update(EventModel model);
        void Delete(Guid id);
    }
}
