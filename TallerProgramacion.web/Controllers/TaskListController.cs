using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Mvc;
using TallerProgramacion.web.Core;
using TallerProgramacion.web.DTOs;
using TallerProgramacion.web.Services.Abstractions;

namespace TallerProgramacion.web.Controllers
{
    public class TaskListController : Controller
    {
        private readonly ITaskList _taskListService;
        private readonly INotyfService _notyfService;

        public TaskListController(ITaskList taskList, INotyfService notyfService)
        {
            _taskListService = taskList;
            _notyfService = notyfService;

        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                Response<List<TaskDTO>> response = await _taskListService.GetListAsync();

                if (!response.IsSuccess)
                {
                    var msg = response.Message;

                    if (response.Errors != null && response.Errors.Count > 0)
                    {
                        msg += " | " + string.Join(" | ", response.Errors);
                    }

                    ViewBag.ErrorMessage = msg;
                    return View(new List<TaskDTO>());
                }



                return View(response.Result);
            }
            catch (Exception ex)
            {
                var error = ex.Message;

                if (ex.InnerException != null)
                {
                    error += " | Inner: " + ex.InnerException.Message;
                }

                ViewBag.ErrorMessage = error;
                return View(new List<TaskDTO>());
            }

        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] TaskDTO dto)
        {
            if (!ModelState.IsValid)
            {
                _notyfService.Error("Debe ajustar los errores de validación");
                return View(dto);
            }

            Response<TaskDTO> response = await _taskListService.CreateAsync(dto);

            if (!response.IsSuccess)
            {
                _notyfService.Error(response.Message);
                return View(dto);
            }

            _notyfService.Success(response.Message);
            return RedirectToAction(nameof(Index));
        }
    }
}
