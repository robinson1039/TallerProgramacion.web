using TallerProgramacion.web.Data.Entities;
using TallerProgramacion.web.Services.Abstractions;

namespace TallerProgramacion.web.Services.Implementations
{
    public class SurveyService : ISurveyService
    {
        private readonly List<SurveyModel> _surveys = new();

        public List<SurveyModel> GetAll()
        {
            return _surveys.ToList();
        }

        public SurveyModel GetById(Guid id)
        {
            return _surveys.FirstOrDefault(s => s.Id == id);
        }

        public void AddSurvey(SurveyModel survey)
        {
            _surveys.Add(survey);
        }

        public void AddResponse(Guid surveyId, ResponseModel response)
        {
            var survey = GetById(surveyId);
            if (survey != null)
                survey.Respuestas.Add(response);
        }

        public Dictionary<Guid, List<string>> GetResults(Guid surveyId)
        {
            var survey = GetById(surveyId);

            var result = new Dictionary<Guid, List<string>>();

            foreach (var question in survey.Preguntas)
            {
                result[question.Id] = survey.Respuestas
                    .Where(r => r.RespuestasPorPregunta.ContainsKey(question.Id))
                    .Select(r => r.RespuestasPorPregunta[question.Id])
                    .ToList();
            }

            return result;
        }
    }
}
