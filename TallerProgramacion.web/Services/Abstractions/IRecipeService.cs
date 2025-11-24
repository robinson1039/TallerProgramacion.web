using TallerProgramacion.web.Data.Entities;

namespace TallerProgramacion.web.Services.Abstractions
{
    public interface IRecipeService
    {
        List<RecipeModel> GetAll();
        RecipeModel GetById(Guid id);
        void Add(RecipeModel model);
        void Update(RecipeModel model);
        void Delete(Guid id);
        List<RecipeModel> Search(string query, string categoria);
    }
}
