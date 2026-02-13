using AutoMapper;
using Naava.Application.DTO.BusinessStates;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class BusinessStatesMapperProfile : Profile
    {
        public BusinessStatesMapperProfile()
        {
            CreateMap<BusinessStatesRequest, BusinessStates>();
            CreateMap<BusinessStates, BusinessStatesResponse>().IncludeAllDerived().ReverseMap();
        }
    }
}
