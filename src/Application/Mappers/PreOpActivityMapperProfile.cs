using AutoMapper;
using Naava.Application.DTO.PreOpActivity;
using Naava.Core.Entities;


namespace Naava.Application.Mappers
{
    public class PreOpActivityMapperProfile : Profile
    {
        public PreOpActivityMapperProfile()
        {
            CreateMap<PreOpActivityRequest, PreOpActivity>();
            CreateMap<PreOpActivity, PreOpActivityResponse>().ReverseMap();

        }
    }
}
