using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TallerProgramacion.web.Core;
using TallerProgramacion.web.Data;
using TallerProgramacion.web.Data.Entities;
using TallerProgramacion.web.DTOs;
using TallerProgramacion.web.Services.Abstractions;

namespace TallerProgramacion.web.Services.Implementations
{
    public class TaskListService : ITaskList
    {
        private readonly DataContext _context;
        private readonly IMapper _mapper;
        public TaskListService(DataContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<Response<TaskDTO>> CreateAsync(TaskDTO dto)
        {
            try
            {
                TaskList taskList = new TaskList
                {
                    Id = Guid.NewGuid(),
                    Descripcion = dto.Descripcion,
                    Estado = dto.Status
                };

                await _context.TasksList.AddAsync(taskList);
                await _context.SaveChangesAsync();

                dto.Id = taskList.Id;

                return Response<TaskDTO>.Success(dto, "Especialista creado con éxito");
            }
            catch (Exception ex)
            {
                return Response<TaskDTO>.Failure(ex);
            }
        }

        public async Task<Response<object>> DeleteAsync(Guid id)
        {
            try
            {
                TaskList? taskList = await _context.TasksList.FirstOrDefaultAsync(s => s.Id == id);

                if (taskList == null)
                {
                    return Response<object>.Failure($"no existe servicio con id: {id}");
                }
                _context.TasksList.Remove(taskList);
                await _context.SaveChangesAsync();
                return Response<object>.Success("Servicio eliminado con exito");
            }
            catch (Exception ex)
            {
                return Response<object>.Failure(ex);
            }
        }

        public async Task<Response<TaskDTO>> EditAsync(TaskDTO dto)
        {
            try
            {
                TaskList? taskList = await _context.TasksList.FirstOrDefaultAsync(s => s.Id == dto.Id);
                if (taskList is null)
                {
                    return Response<TaskDTO>.Failure($"No existe servicio con id:{dto.Id}");
                }

                _mapper.Map(dto, taskList); // actualiza propiedades sin crear un nuevo objeto
                                           // await _context.SaveChangesAsync();


                // service = _mapper.Map<Service>(dto);
                _context.TasksList.Update(taskList);
                await _context.SaveChangesAsync();

                return Response<TaskDTO>.Success(dto, "Servicio actualizado con éxito");
            }
            catch (Exception ex)
            {
                return Response<TaskDTO>.Failure(ex);
            }
        }

        public async Task<Response<List<TaskDTO>>> GetListAsync()
        {
            try
            {
                List<TaskList> taskLists = await _context.TasksList.ToListAsync();

                List<TaskDTO> list = _mapper.Map<List<TaskDTO>>(taskLists);

                return Response<List<TaskDTO>>.Success(list);
            }
            catch (Exception ex)
            {
                return Response<List<TaskDTO>>.Failure(ex);
            }
        }


        public async Task<Response<TaskDTO>> GetOneAsync(Guid id)
        {
            try
            {
                TaskList? taskList = await _context.TasksList
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (taskList is null)
                {
                    return Response<TaskDTO>.Failure($"No existe servicio con id: {id}");
                }

                TaskDTO dto = _mapper.Map<TaskDTO>(taskList);

                return Response<TaskDTO>.Success(dto, "Servicio obtenido con éxito");
            }
            catch (Exception ex)
            {
                return Response<TaskDTO>.Failure(ex);
            }
        }


        public async Task<Response<object>> ToggleAsync(ToggleTaskListStatusDTO dto)
        {
            try
            {
                TaskList? taskLists = await _context.TasksList.FirstOrDefaultAsync(s => s.Id == dto.Id);

                if (taskLists is null)
                {
                    return Response<object>.Failure($"No existe servicio con id: {dto.Id}");
                }

                taskLists.Estado = !taskLists.Estado;
                _context.TasksList.Update(taskLists);
                await _context.SaveChangesAsync();

                return Response<object>.Success(null, "Estado de servicio actualizado con éxito");
            }
            catch (Exception ex)
            {
                return Response<object>.Failure(ex);
            }
        }
    }
}
