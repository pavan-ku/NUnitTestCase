using AutoMapper;
using Naava.Application.DTO.Stages;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class StagesMapperProfile : Profile
    {
        public StagesMapperProfile()
        {
            CreateMap<StageRequest, Stages>().ReverseMap();
            CreateMap<Stages, StageResponse>().ReverseMap();
        }
    }
}
