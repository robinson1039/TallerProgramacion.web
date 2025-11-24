namespace TallerProgramacion.web.Data.Entities
{
    public class ResumenMensualModel
    {
        public int Mes { get; set; }
        public int Año { get; set; }

        public Dictionary<string, decimal> TotalesPorCategoria { get; set; }
            = new Dictionary<string, decimal>();

        public decimal TotalGeneral =>
            TotalesPorCategoria.Values.Sum();
    }
}
