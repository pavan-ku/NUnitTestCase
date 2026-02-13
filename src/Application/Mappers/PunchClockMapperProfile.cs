
using AutoMapper;
using Naava.Application.DTO.PunchClock;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class PunchClockMapperProfile : Profile
    {
        public PunchClockMapperProfile()
        {
            CreateMap<PunchClockInRequest, PunchClock>().ReverseMap();
            CreateMap<PunchClockOutRequest, PunchClock>().ReverseMap();
            CreateMap<PunchClockResponse, PunchClock>().ReverseMap();

        }
    }
}
