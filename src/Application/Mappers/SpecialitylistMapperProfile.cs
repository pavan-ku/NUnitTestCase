using AutoMapper;
using Naava.Application.DTO.Specialitylist;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class SpecialitylistMapperProfile : Profile
    {
        public SpecialitylistMapperProfile()
        {
            CreateMap<SpecialitylistRequest, Specialitylist>();
            CreateMap<Specialitylist, SpecialitylistResponse>();
        }
    }
}
