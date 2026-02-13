using AutoMapper;
using Naava.Application.DTO.PredefinedQuestionnaire;
using Naava.Core.Entities;
using Newtonsoft.Json;

namespace Naava.Application.Mappers
{
    public class PredefinedQuestionnaireMapperProfile : Profile
    {
        public PredefinedQuestionnaireMapperProfile()
        {
            CreateMap<PredefinedQuesnnaireRequest, PredefinedQuestionnaire>().ReverseMap();
            CreateMap<PredefinedQuestionnaire, PredefinedQuestionnaireResponse>().ReverseMap();
        }
    }
    public class PredefinedQuestionnaireRequestProfile : Profile
    {
        public PredefinedQuestionnaireRequestProfile()
        {
            CreateMap<PredefinedQuesnnaireRequest, PredefinedQuestionnaire>()
                .ForMember(src => src.Questionnaire, opt => opt.MapFrom(opt => JsonConvert.SerializeObject(opt.Questionnaire)));
        }
    }
    public class predefinedQuestionnaireResponseProfile : Profile
    {
        public predefinedQuestionnaireResponseProfile()
        {
            CreateMap<PredefinedQuestionnaire, PredefinedQuestionnaireResponse>()
                .ForMember(src => src.Questionnaire, opt => opt.MapFrom(src => GetPredefinedQuestion(src.Questionnaire)));
        }
        private List<Questionnaire> GetPredefinedQuestion(string questionnaire)
        {
            var Questions = JsonConvert.DeserializeObject<List<Questionnaire>>(questionnaire);
            return Questions;
        }
    }
}
