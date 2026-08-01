using AutoMapper;
using TaskManagerApi.Api.DTOs;
using TaskManagerApi.Api.Models.Entities;

namespace TaskManagerApi.Api.Mapping;

/// <summary>
/// The single source of truth for how entities and DTOs map onto each other.
/// No other class should hand-write these field assignments.
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Entity -> response DTO (used whenever a task is returned to a client)
        CreateMap<TaskItem, TaskItemDto>();

        // Create request -> entity: CreatedAt is never supplied by the client,
        // it's always stamped by the server at the moment of creation.
        CreateMap<CreateTaskRequest, TaskItem>()
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));

        // Update request -> entity: only Title/IsCompleted get overwritten when
        // mapping onto an existing tracked TaskItem (Id/CreatedAt/UserId untouched).
        CreateMap<UpdateTaskRequest, TaskItem>();
    }
}
