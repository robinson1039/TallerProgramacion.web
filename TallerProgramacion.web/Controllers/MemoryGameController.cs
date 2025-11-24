using Microsoft.AspNetCore.Mvc;
using TallerProgramacion.web.Data.Entities;
using TallerProgramacion.web.Services.Abstractions;

namespace TallerProgramacion.web.Controllers
{
    public class MemoryGameController : Controller
    {
        private readonly IMemoryGameService _service;

        public MemoryGameController(IMemoryGameService service)
        {
            _service = service;
        }

        public IActionResult Index(int level = 1)
        {
            int pairs = level switch
            {
                1 => 6,
                2 => 8,
                3 => 10,
                _ => 6
            };

            var model = new MemoryGameModel
            {
                Cards = _service.GenerateCards(pairs)
            };

            ViewBag.Level = level;
            return View(model);
        }
    }
}
