using AutoMapper;

using Naava.Application.DTO.Shift;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class ShiftMapperProfile : Profile
    {
        public ShiftMapperProfile()
        {
            CreateMap<Shift, ShiftRequest>().ReverseMap();
            CreateMap<Shift, ShiftResponse>().ReverseMap();
        }
    }
}
