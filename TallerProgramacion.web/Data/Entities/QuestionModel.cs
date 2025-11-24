namespace TallerProgramacion.web.Data.Entities
{
    public class QuestionModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Texto { get; set; }
    }
}
