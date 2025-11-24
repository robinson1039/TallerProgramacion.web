using AutoMapper;
using TallerProgramacion.web.Data.Entities;
using TallerProgramacion.web.DTOs;

namespace TallerProgramacion.web.Core
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<TaskList, TaskDTO>().ReverseMap();
        }
    }
}
