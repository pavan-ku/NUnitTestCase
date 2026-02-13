using AutoMapper;
using Naava.Application.DTO.FeedBack;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class FeedBackMapperProfile : Profile
    {
        public FeedBackMapperProfile()
        {
            CreateMap<FeedBackRequest, FeedBack>();
            CreateMap<FeedBack, FeedBackResponse>().IncludeAllDerived().ReverseMap();

        }
    }
}
