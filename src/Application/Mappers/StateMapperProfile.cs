using AutoMapper;
using Naava.Application.DTO.State;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class StateMapperProfile : Profile
    {
        public StateMapperProfile()
        {
            CreateMap<States, StateRequest>().ReverseMap();
            CreateMap<States, StateResponse>().ReverseMap();
        }
    }
}
