using AutoMapper;
using Naava.Application.DTO.SurveyAnswer;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class SurveyAnswerMapperProfile : Profile
    {
        public SurveyAnswerMapperProfile()
        {
            CreateMap<SurveyAnswer, SurveyAnswerRequest>().ReverseMap();
            CreateMap<SurveyAnswer, SurveyAnswerResponse>().ReverseMap();
            CreateMap<Survey, SentimentAnalysisResponse>().ReverseMap();
        }
    }
}
