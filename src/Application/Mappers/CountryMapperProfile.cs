using AutoMapper;
using Naava.Application.DTO.Country;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class CountryMapperProfile : Profile
    {
        public CountryMapperProfile()
        {
            CreateMap<Country, CountryRequest>().ReverseMap();
            CreateMap<Country, CountryResponse>().ReverseMap();
        }
    }
}
