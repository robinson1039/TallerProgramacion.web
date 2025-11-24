using Microsoft.AspNetCore.Mvc;
using TallerProgramacion.web.Data.Entities;
using TallerProgramacion.web.Services.Abstractions;

namespace TallerProgramacion.web.Controllers
{
    public class TipCalculatorController : Controller
    {
        private readonly ITipCalculator _calculator;

        public TipCalculatorController(ITipCalculator calculator)
        {
            _calculator = calculator;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new TipModel());
        }

        [HttpPost]
        public IActionResult Index(TipModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = _calculator.Calcular(model);
            return View(result);
        }

    }
}
