using AutoMapper;
using TaskApp.Application.Dtos;
using TaskApp.Domain.Entities;

namespace TaskApp.Application.Mapping
{
    public class TaskProfile : Profile
    {
        public TaskProfile()
        {
            CreateMap<TaskItem, TaskItemDto>();

            CreateMap<CreateTaskItemDto, TaskItem>()
                .ForMember(destination => destination.Id, options => options.Ignore())
                .ForMember(destination => destination.IsDone, options => options.MapFrom(_ => false))
                .ForMember(destination => destination.CreatedAt, options => options.MapFrom(_ => DateTime.UtcNow));

            CreateMap<UpdateTaskItemDto, TaskItem>()
                .ForMember(destination => destination.Id, options => options.Ignore())
                .ForMember(destination => destination.CreatedAt, options => options.Ignore());
        }
    }
}
