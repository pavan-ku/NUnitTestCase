using AutoMapper;
using Naava.Application.DTO.BackgroundCheck;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class BackgroundCheckMapper : Profile
    {
        public BackgroundCheckMapper()
        {
            CreateMap<BackgroundCheckRequest, BackgroundCheck>().ReverseMap();
            CreateMap<BackgroundCheck, BackgroundCheckResponse>().ReverseMap();
        }
    }
}
