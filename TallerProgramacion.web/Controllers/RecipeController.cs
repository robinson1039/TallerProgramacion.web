using Microsoft.AspNetCore.Mvc;
using TallerProgramacion.web.Data.Entities;
using TallerProgramacion.web.Services.Abstractions;

namespace TallerProgramacion.web.Controllers
{
    public class RecipeController : Controller
    {
        private readonly IRecipeService _service;

        public RecipeController(IRecipeService service)
        {
            _service = service;
        }

        public IActionResult Index(string search, string category)
        {
            var recipes = _service.Search(search, category);
            ViewBag.Categories = new List<string> { "Desayuno", "Almuerzo", "Cena", "Postre", "Vegetariana", "Bebidas" };
            return View(recipes);
        }

        public IActionResult Create()
        {
            return View(new RecipeModel());
        }

        [HttpPost]
        public IActionResult Create(RecipeModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _service.Add(model);
            return RedirectToAction("Index");
        }

        public IActionResult Details(Guid id)
        {
            var recipe = _service.GetById(id);
            return View(recipe);
        }

        public IActionResult Delete(Guid id)
        {
            _service.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
