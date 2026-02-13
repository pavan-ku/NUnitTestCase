using AutoMapper;
using Naava.Application.DTO.QuestionnairePattern;
using Naava.Core.Entities;
using Newtonsoft.Json;

namespace Naava.Application.Mappers
{
    public class QuestionnairePatternMapper : Profile
    {
        public QuestionnairePatternMapper()
        {
            CreateMap<QuestionnairePatternRequest, QuestionnairePattern>().ReverseMap();
            CreateMap<QuestionnairePattern, QuestionnairePatternResponse>().ReverseMap();
        }
    }
    public class QuestionnairePatternRequestProfile : Profile
    {
        public QuestionnairePatternRequestProfile()
        {
            CreateMap<QuestionnairePatternRequest, QuestionnairePattern>().ForMember(dest => dest.Questionnaire, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.Questionnaire)));
        }
    }
    public class QuestionnaireResponseProfile : Profile
    {
        public QuestionnaireResponseProfile()
        {
            CreateMap<QuestionnairePattern, QuestionnairePatternResponse>().
                ForMember(dest => dest.Questionnaire, opt => opt.MapFrom(src => GetQuestionnaireList(src.Questionnaire)));
        }
        private List<Questionnaire> GetQuestionnaireList(string questionnaireJson)
        {
            var questionnaire = JsonConvert.DeserializeObject<List<Questionnaire>>(questionnaireJson);
            return questionnaire;
        }
    }

}
