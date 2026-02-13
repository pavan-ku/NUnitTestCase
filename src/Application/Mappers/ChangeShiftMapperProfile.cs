using AutoMapper;
using Naava.Application.DTO.ChangeShift;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class ChangeShiftMapperProfile : Profile
    {
        public ChangeShiftMapperProfile()
        {
            CreateMap<ChangeShift, ChangeShiftRequest>().ReverseMap();
            CreateMap<ChangeShift, ChangeShiftResponse>().ReverseMap();
        }
    }
}
