using AutoMapper;
using Naava.Application.DTO.PreOpActivityInsurerCarePlan;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class PreopInsurerCarePlanMapperProfile : Profile
    {
        public PreopInsurerCarePlanMapperProfile()
        {
            CreateMap<PreOpActivityInsurerCarePlanRequest, PreOpActivityInsurerCarePlan>();
            CreateMap<PreOpActivityInsurerCarePlan, PreOpActivityInsurerCarePlanResponse>().IncludeAllDerived().ReverseMap();
        }
    }
}
