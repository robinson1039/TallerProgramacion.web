using Microsoft.AspNetCore.Mvc;
using TallerProgramacion.web.Data.Entities;
using TallerProgramacion.web.Services.Abstractions;

namespace TallerProgramacion.web.Controllers
{
    public class NotesController : Controller
    {
        private readonly INoteService _service;

        public NotesController(INoteService service)
        {
            _service = service;
        }

        public IActionResult Index(string? search)
        {
            var notas = _service.ObtenerNotas(search);
            ViewBag.Search = search;
            return View(notas);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateNoteModel());
        }

        [HttpPost]
        public IActionResult Create(CreateNoteModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var nota = new NoteModel
            {
                Titulo = model.Titulo,
                Contenido = model.Contenido,
                Categoria = model.Categoria
            };

            _service.CrearNota(nota);

            return RedirectToAction("Index");
        }

        public IActionResult Delete(Guid id)
        {
            _service.EliminarNota(id);
            return RedirectToAction("Index");
        }
    }
}
