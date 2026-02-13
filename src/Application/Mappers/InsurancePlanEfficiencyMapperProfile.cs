using AutoMapper;
using Naava.Application.DTO.InsurancePlanEfficiency;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class InsurancePlanEfficiencyMapperProfile : Profile
    {
        public InsurancePlanEfficiencyMapperProfile()
        {
            CreateMap<InsurancePlanEfficiency, InsurancePlanEfficiencyRequest>().ReverseMap();
            CreateMap<InsurancePlanEfficiency, InsurancePlanEfficiencyResponse>().ReverseMap();
        }
    }
}
