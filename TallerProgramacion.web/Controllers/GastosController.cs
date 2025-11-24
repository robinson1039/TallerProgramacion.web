using Microsoft.AspNetCore.Mvc;
using TallerProgramacion.web.Data.Entities;
using TallerProgramacion.web.Services.Abstractions;

namespace TallerProgramacion.web.Controllers
{
    public class GastosController : Controller
    {
        private readonly IGastoService _service;

        public GastosController(IGastoService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var gastos = _service.ObtenerTodos();
            return View(gastos);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new GastoCreateModel());
        }

        [HttpPost]
        public IActionResult Create(GastoCreateModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _service.Agregar(new GastoModel
            {
                Fecha = model.Fecha,
                Categoria = model.Categoria,
                Descripcion = model.Descripcion,
                Monto = model.Monto
            });

            return RedirectToAction("Index");
        }

        public IActionResult Resumen(int mes, int año)
        {
            if (mes == 0) mes = DateTime.Now.Month;
            if (año == 0) año = DateTime.Now.Year;

            var resumen = _service.ObtenerResumen(mes, año);
            return View(resumen);
        }
    }
}
