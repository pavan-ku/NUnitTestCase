using AutoMapper;
using Naava.Application.DTO.AccumulatedLeave;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class AccumulatedLeaveMapperProfile : Profile
    {
        public AccumulatedLeaveMapperProfile()
        {
            CreateMap<AccumulatedLeave, AccumulatedLeaveRequest>().ReverseMap();
            CreateMap<AccumulatedLeave, AccumulatedLeaveResponse>().ReverseMap();
        }
    }
}
