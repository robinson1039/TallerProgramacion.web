using TallerProgramacion.web.Data.Entities;
using TallerProgramacion.web.Services.Abstractions;

namespace TallerProgramacion.web.Services.Implementations
{
    public class RecipeService : IRecipeService
    {
        private readonly List<RecipeModel> _recipes = new();

        public List<RecipeModel> GetAll()
        {
            return _recipes.ToList();
        }

        public RecipeModel GetById(Guid id)
        {
            return _recipes.FirstOrDefault(r => r.Id == id);
        }

        public void Add(RecipeModel model)
        {
            _recipes.Add(model);
        }

        public void Update(RecipeModel model)
        {
            var existing = GetById(model.Id);
            if (existing != null)
            {
                existing.Titulo = model.Titulo;
                existing.Descripcion = model.Descripcion;
                existing.Ingredientes = model.Ingredientes;
                existing.Pasos = model.Pasos;
                existing.Categoria = model.Categoria;
                existing.TiempoPreparacion = model.TiempoPreparacion;
            }
        }

        public void Delete(Guid id)
        {
            var recipe = GetById(id);
            if (recipe != null)
                _recipes.Remove(recipe);
        }

        public List<RecipeModel> Search(string query, string categoria)
        {
            return _recipes
                .Where(r =>
                    (string.IsNullOrEmpty(query) ||
                     r.Titulo.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                     r.Ingredientes.Contains(query, StringComparison.OrdinalIgnoreCase))
                    &&
                    (string.IsNullOrEmpty(categoria) || r.Categoria == categoria)
                )
                .ToList();
        }
    }
}
