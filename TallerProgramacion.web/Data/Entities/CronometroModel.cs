namespace TallerProgramacion.web.Data.Entities
{
    public class CronometroModel
    {
        public string TiempoActual { get; set; } = "00:00:00.00";
        public List<string> Laps { get; set; } = new List<string>();
    }
}
