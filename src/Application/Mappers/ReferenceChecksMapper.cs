using AutoMapper;
using Naava.Application.DTO.ReferenceChecks;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class ReferenceChecksMapper : Profile
    {
        public ReferenceChecksMapper()
        {
            CreateMap<ReferenceChecksRequest, ReferenceCheck>().ReverseMap();
            CreateMap<ReferenceCheck, ReferenceChecksResponse>().ReverseMap();
        }
    }
}
