using AutoMapper;
using Naava.Application.DTO.TenantBasicDetails;
using Naava.Core.Entities;
using Newtonsoft.Json;

namespace Naava.Application.Mappers
{
    public class TenatBasicDetailMapperProfile : Profile
    {
        public TenatBasicDetailMapperProfile()
        {
            CreateMap<TenantBasicDetailsRequest, TenantBasicDetail>()
                   .ForMember(dest => dest.permittedUsers, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.permittedUsers)))
                   .ForMember(dest => dest.MedicalServiceId, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.MedicalServiceId)));

            CreateMap<TenantBasicDetail, TenantBasicDetailsResponse>()
                   .ForMember(dest => dest.permittedUsers, opt => opt.MapFrom(src => JsonConvert.DeserializeObject(src.permittedUsers)))
                   .ForMember(dest => dest.MedicalServiceId, opt => opt.MapFrom(src => JsonConvert.DeserializeObject(src.MedicalServiceId)));

        }
    }
}
