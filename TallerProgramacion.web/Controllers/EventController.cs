using Microsoft.AspNetCore.Mvc;
using TallerProgramacion.web.Data.Entities;
using TallerProgramacion.web.Services.Abstractions;

namespace TallerProgramacion.web.Controllers
{
    public class EventController : Controller
    {
        private readonly IEventService _service;

        public EventController(IEventService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var events = _service.GetAll();
            return View(events);
        }

        public IActionResult Create()
        {
            return View(new EventModel());
        }

        [HttpPost]
        public IActionResult Create(EventModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _service.Add(model);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(Guid id)
        {
            var model = _service.GetById(id);
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(EventModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _service.Update(model);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(Guid id)
        {
            _service.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
