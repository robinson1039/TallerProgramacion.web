using Microsoft.AspNetCore.Mvc;
using TallerProgramacion.web.Data.Entities;
using TallerProgramacion.web.Services.Abstractions;

namespace TallerProgramacion.web.Controllers
{
    public class ReservasController : Controller
    {
        private readonly IReservaService _service;

        public ReservasController(IReservaService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var reservas = _service.ObtenerReservas();
            return View(reservas);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CrearReservaModel());
        }

        [HttpPost]
        public IActionResult Create(CrearReservaModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Validar disponibilidad
            if (!_service.ExisteDisponibilidad(model.Fecha))
            {
                ModelState.AddModelError("", "Ya existe una reserva en este horario.");
                return View(model);
            }

            var reserva = new ReservaModel
            {
                NombreCliente = model.NombreCliente,
                Fecha = model.Fecha,
                Servicio = model.Servicio
            };

            _service.CrearReserva(reserva);

            return RedirectToAction("Index");
        }
    }
}
