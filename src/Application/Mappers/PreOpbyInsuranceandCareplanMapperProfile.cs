using AutoMapper;
using Naava.Application.DTO.PreOpbyInsuranceandCareplan;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class PreOpbyInsuranceandCareplanMapperProfile : Profile
    {
        public PreOpbyInsuranceandCareplanMapperProfile()
        {
            CreateMap<PreOpbyInsuranceandCareplanRequest, PreOpbyInsuranceandCareplan>().ReverseMap();

            CreateMap<PreOpbyInsuranceandCareplan, PreOpbyInsuranceandCareplanResponse>().ReverseMap();
        }
    }
}
