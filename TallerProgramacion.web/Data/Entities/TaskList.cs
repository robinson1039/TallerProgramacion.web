namespace TallerProgramacion.web.Data.Entities
{
    public class TaskList
    {
        public Guid Id { get; set; }

        public required string Descripcion { get; set; } = string.Empty;

        public bool Estado { get; set; } = false;

    }
}
