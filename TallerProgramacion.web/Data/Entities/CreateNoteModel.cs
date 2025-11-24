namespace TallerProgramacion.web.Data.Entities
{
    public class CreateNoteModel
    {
        public string Titulo { get; set; } = string.Empty;
        public string Contenido { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;

        public List<string> CategoriasDisponibles { get; set; } =
            new() { "Trabajo", "Personal", "Ideas", "Estudio", "Recordatorios" };
    }
}
