using AutoMapper;
using TaskManagerApi.Api.DTOs;
using TaskManagerApi.Api.Models.Entities;

namespace TaskManagerApi.Api.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<TaskItem, TaskItemDto>();

        CreateMap<CreateTaskRequest, TaskItem>()
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));

        CreateMap<UpdateTaskRequest, TaskItem>();
    }
}
