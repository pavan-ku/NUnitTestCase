using AutoMapper;
using Naava.Application.DTO.Location;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class LocationMapperProfile : Profile
    {
        public LocationMapperProfile()
        {
            CreateMap<LocationRequest, Location>();
            CreateMap<Location, LocationResponse>().IncludeAllDerived().ReverseMap();

        }

    }
}
