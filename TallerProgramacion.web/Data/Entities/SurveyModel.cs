namespace TallerProgramacion.web.Data.Entities
{
    public class SurveyModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Titulo { get; set; }
        public string Descripcion { get; set; }

        public List<QuestionModel> Preguntas { get; set; } = new();
        public List<ResponseModel> Respuestas { get; set; } = new();
    }
}
