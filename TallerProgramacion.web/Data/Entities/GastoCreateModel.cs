namespace TallerProgramacion.web.Data.Entities
{
    public class GastoCreateModel
    {
        public DateTime Fecha { get; set; } = DateTime.Now;
        public string Categoria { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public decimal Monto { get; set; }
    }
}
