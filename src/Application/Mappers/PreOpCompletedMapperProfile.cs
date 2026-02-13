using AutoMapper;
using Naava.Application.DTO.PreOpCompleted;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class PreOpCompletedMapperProfile : Profile
    {
        public PreOpCompletedMapperProfile()
        {
            CreateMap<PreOpCompleted, PreOpCompletedRequest>().ReverseMap();
            CreateMap<PreOpCompleted, PreOpCompletedResponse>().ReverseMap();
        }
    }
}
