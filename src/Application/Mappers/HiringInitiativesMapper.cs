using AutoMapper;
using Naava.Application.DTO.HiringInitiatives;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class HiringInitiativesMapper : Profile
    {
        public HiringInitiativesMapper()
        {
            CreateMap<HiringInitiativesRequest, HiringInitiatives>().ReverseMap();
            CreateMap<HiringInitiatives, HiringInitiativesResponse>().ReverseMap();
        }
    }


}
