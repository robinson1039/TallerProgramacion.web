using TallerProgramacion.web.Core;
using TallerProgramacion.web.DTOs;

namespace TallerProgramacion.web.Services.Abstractions
{
    public interface ITaskList
    {
        // Crear una tarea
        Task<Response<TaskDTO>> CreateAsync(TaskDTO dto);

        // Editar especialista
        Task<Response<TaskDTO>> EditAsync(TaskDTO dto);

        // Eliminar especialista
        Task<Response<object>> DeleteAsync(Guid id);

        // Obtener un especialista por Id
        Task<Response<TaskDTO>> GetOneAsync(Guid id);

        // Obtener todos los especialistas
        Task<Response<List<TaskDTO>>> GetListAsync();
        // Alternar estado (activar/desactivar)
        Task<Response<object>> ToggleAsync(ToggleTaskListStatusDTO dto);
    }
}
