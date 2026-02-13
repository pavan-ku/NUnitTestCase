using AutoMapper;
using Naava.Application.DTO.SurveyQuestions;
using Naava.Core.Entities;
using System.Text.Json;

namespace Naava.Application.Mappers
{
    public class SurveyQuestionsMapperProfile : Profile
    {
        public SurveyQuestionsMapperProfile()
        {
            CreateMap<SurveyQuestionsRequest, SurveyQuestions>()
                .ForMember(dest => dest.Options, opt => opt.MapFrom((src, _) =>
                JsonSerializer.Serialize(src.Options)));
            CreateMap<SurveyQuestions, SurveyQuestionsResponse>()
                .ForMember(dest => dest.Options, opt => opt.MapFrom((src, _) =>
                JsonSerializer.Deserialize<string[]>(src.Options)));
        }
    }
}
