using AutoMapper;
using Naava.Application.DTO.PerformanceNotes;
using Naava.Application.DTO.SetGoal;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class SetGoalMapperProfile : Profile
    {
        public SetGoalMapperProfile()
        {
            CreateMap<SetGoalRequest, SetGoal>().ReverseMap();
            CreateMap<SetGoal, SetGoalResponse>().ReverseMap();
            CreateMap<PerformanceGoal, PerfromanceGoalResponse>().ReverseMap();

            CreateMap<PerformanceNotesRequest, PerformanceNotes>().ReverseMap();
            CreateMap<PerformanceNotes, PerformanceNotesResponse>().ReverseMap();
        }

    }
}
