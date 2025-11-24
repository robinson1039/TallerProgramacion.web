using Microsoft.AspNetCore.Mvc;
using TallerProgramacion.web.Data.Entities;
using TallerProgramacion.web.Services.Abstractions;

namespace TallerProgramacion.web.Controllers
{
    public class SurveyController : Controller
    {
        private readonly ISurveyService _service;

        public SurveyController(ISurveyService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            return View(_service.GetAll());
        }

        public IActionResult Create()
        {
            return View(new SurveyModel());
        }

        [HttpPost]
        public IActionResult Create(SurveyModel model)
        {
            _service.AddSurvey(model);
            return RedirectToAction("AddQuestions", new { id = model.Id });
        }

        public IActionResult AddQuestions(Guid id)
        {
            var survey = _service.GetById(id);
            return View(survey);
        }

        [HttpPost]
        public IActionResult AddQuestion(Guid id, string texto)
        {
            var survey = _service.GetById(id);
            survey.Preguntas.Add(new QuestionModel { Texto = texto });
            return RedirectToAction("AddQuestions", new { id });
        }

        public IActionResult Answer(Guid id)
        {
            var survey = _service.GetById(id);
            return View(survey);
        }

        [HttpPost]
        public IActionResult Answer(Guid id, Dictionary<Guid, string> respuestas)
        {
            var response = new ResponseModel
            {
                SurveyId = id,
                RespuestasPorPregunta = respuestas
            };

            _service.AddResponse(id, response);
            return RedirectToAction("Results", new { id });
        }

        public IActionResult Results(Guid id)
        {
            var survey = _service.GetById(id);
            var results = _service.GetResults(id);

            ViewBag.Survey = survey;
            return View(results);
        }
    }
}
