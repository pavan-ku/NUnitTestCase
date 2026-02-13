using AutoMapper;
using Naava.Application.DTO.Modules;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class ModulesMapperProfile : Profile
    {
        public ModulesMapperProfile()
        {
            CreateMap<ModulesRequest, Modules>().ReverseMap();
            CreateMap<ModulesResponse, Modules>().ReverseMap();
        }
    }
}
