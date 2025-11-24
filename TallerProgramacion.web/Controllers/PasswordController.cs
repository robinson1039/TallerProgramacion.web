using Microsoft.AspNetCore.Mvc;
using TallerProgramacion.web.Data.Entities;
using TallerProgramacion.web.Services.Abstractions;

namespace TallerProgramacion.web.Controllers
{
    public class PasswordController : Controller
    {
        private readonly IPasswordGenerator _generator;

        public PasswordController(IPasswordGenerator generator)
        {
            _generator = generator;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new PasswordModel());
        }

        [HttpPost]
        public IActionResult Index(PasswordModel model, string action)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Si el usuario hace "Generar" (o puede venir por defecto)
            try
            {
                model.Generated = _generator.Generate(
                    Math.Clamp(model.Length, 4, 128),
                    model.IncludeUpper,
                    model.IncludeLower,
                    model.IncludeDigits,
                    model.IncludeSymbols
                );
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }

            return View(model);
        }
    }
}
