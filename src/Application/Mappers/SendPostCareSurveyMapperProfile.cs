using AutoMapper;
using Naava.Application.DTO.SendPostCareSurvey;
using Naava.Core.Entities;
using Newtonsoft.Json;

namespace Naava.Application.Mappers
{
    public class SendPostCareSurveyMapperProfile : Profile
    {
        public SendPostCareSurveyMapperProfile()
        {
            CreateMap<SendPostCareSurvey, SendPostCareSurveyRequest>();
            CreateMap<SendPostCareSurvey, SendPostCareSurveyResponse>();
        }

    }
    public class SendPostCareSurveyRequestProfile : Profile
    {
        public SendPostCareSurveyRequestProfile()
        {
            CreateMap<SendPostCareSurveyRequest, SendPostCareSurvey>().ForMember(dest => dest.Questionnaire, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.Questionnaire)));
        }
    }
    public class SendPostCareSurveyResponseProfile : Profile
    {
        public SendPostCareSurveyResponseProfile()
        {
            CreateMap<SendPostCareSurvey, SendPostCareSurveyResponse>()
                .ForMember(dest => dest.Questionnaire, opt => opt.MapFrom(src => getSurveyList(src.Questionnaire)));
        }
        private List<Questionnaire> getSurveyList(string Surveryjson)
        {
            var survey = JsonConvert.DeserializeObject<List<Questionnaire>>(Surveryjson);
            return survey;
        }
    }



}
