namespace TallerProgramacion.web.Data.Entities
{
    public class ResponseModel
    {
        public Guid SurveyId { get; set; }
        public Dictionary<Guid, string> RespuestasPorPregunta { get; set; } = new();
    }
}
