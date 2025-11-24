using TallerProgramacion.web.Data.Entities;

namespace TallerProgramacion.web.Services.Abstractions
{
    public interface ISurveyService
    {
        List<SurveyModel> GetAll();
        SurveyModel GetById(Guid id);
        void AddSurvey(SurveyModel survey);
        void AddResponse(Guid surveyId, ResponseModel response);
        Dictionary<Guid, List<string>> GetResults(Guid surveyId);
    }
}
