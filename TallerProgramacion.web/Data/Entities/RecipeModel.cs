namespace TallerProgramacion.web.Data.Entities
{
    public class RecipeModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string Ingredientes { get; set; }
        public string Pasos { get; set; }
        public string Categoria { get; set; } // Ej: Postre, Desayuno, Cena, Vegetariana, etc.
        public int TiempoPreparacion { get; set; } // en minutos
    }
}
