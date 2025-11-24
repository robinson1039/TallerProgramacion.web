using Microsoft.AspNetCore.Mvc;
using TallerProgramacion.web.Data.Entities;
using TallerProgramacion.web.Services.Abstractions;

namespace TallerProgramacion.web.Controllers
{
    public class CronometroController : Controller
    {
        private readonly ICronometroService _cronometroService;

        public CronometroController(ICronometroService cronometroService)
        {
            _cronometroService = cronometroService;
        }

        public IActionResult Index()
        {
            var model = new CronometroModel();
            return View(model);
        }
    }
}
