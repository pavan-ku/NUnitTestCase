using AutoMapper;
using Naava.Application.DTO.TimeOff;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class TimeoffMapperProfile : Profile
    {
        public TimeoffMapperProfile()
        {
            CreateMap<TimeOff, TimeOffRequest>().ReverseMap();
            CreateMap<TimeOff, TimeOffResponse>().ReverseMap().IncludeAllDerived();
        }
    }
}
