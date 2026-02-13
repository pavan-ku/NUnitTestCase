using AutoMapper;
using Naava.Application.DTO.Survey;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class SurveyMapperProfile : Profile
    {
        public SurveyMapperProfile()
        {
            CreateMap<Survey, SurveyRequest>().ReverseMap();
            CreateMap<Survey, SurveyResponse>().ReverseMap();
        }
    }
}
