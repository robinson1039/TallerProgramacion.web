namespace TallerProgramacion.web.Data.Entities
{
    public class EventModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan Hora { get; set; }
        public bool Recordatorio { get; set; }
    }
}
