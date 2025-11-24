namespace TallerProgramacion.web.Data.Entities
{
    public class CrearReservaModel
    {
        public string NombreCliente { get; set; } = string.Empty;
        public DateTime Fecha { get; set; } = DateTime.Now;
        public string Servicio { get; set; } = string.Empty;

        public List<string> ServiciosDisponibles { get; set; } =
            new() { "Corte de cabello", "Consulta médica", "Asesoría técnica", "Terapia" };
    }
}
