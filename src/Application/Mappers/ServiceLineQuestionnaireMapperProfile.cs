using AutoMapper;
using Naava.Application.DTO.ServiceLineQuestionnaire;
using Naava.Core.Entities;
using Newtonsoft.Json;

namespace Naava.Application.Mappers
{
    public class ServiceLineQuestionnaireMapperProfile : Profile
    {
        public ServiceLineQuestionnaireMapperProfile()
        {
            CreateMap<ServiceLineQuestionRequest, ServiceLineQuestionnaire>().ReverseMap();
            CreateMap<ServiceLineQuestionnaire, ServiceLineQuestionnaireResponse>().ReverseMap();
        }
    }
    public class ServiceLineQuestionnaireRequestProfile : Profile
    {
        public ServiceLineQuestionnaireRequestProfile()
        {
            CreateMap<ServiceLineQuestionRequest, ServiceLineQuestionnaire>().ForMember(dest => dest.Questionnaire, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.Questionnaire)));
        }
    }
    public class ServiceLineQuestionnaireResponseProfile : Profile
    {
        public ServiceLineQuestionnaireResponseProfile()
        {
            CreateMap<ServiceLineQuestionnaire, ServiceLineQuestionnaireResponse>().ForMember(src => src.Questionnaire, opt => opt.MapFrom(src => JsonConvert.DeserializeObject(src.Questionnaire)));
        }
    }
}
