namespace TallerProgramacion.web.Data.Entities
{
    public class ReservaModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string NombreCliente { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public string Servicio { get; set; } = string.Empty;
    }
}
