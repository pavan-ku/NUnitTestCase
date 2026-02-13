using AutoMapper;
using Naava.Application.DTO.PerformanceReview;
using Naava.Core.Entities;
using Newtonsoft.Json;

namespace Naava.Application.Mappers
{
    public class PerformanceReviewMapperProfile : Profile
    {
        public PerformanceReviewMapperProfile()
        {
            CreateMap<PerformanceReviewRequest, PerformanceReview>().ReverseMap();
            CreateMap<PerformanceReview, PerformanceReviewResponse>().ReverseMap();
        }

    }
    public class PerformanceReviewResponseProfile : Profile
    {
        public PerformanceReviewResponseProfile()
        {
            CreateMap<PerformanceReview, PerformanceReviewResponse>()
                .ForMember(dest => dest.review, opt => opt.MapFrom(src => JsonConvert.DeserializeObject(src.Review)));
        }
    }
    public class PerformanceReviewRequestMapper : Profile
    {
        public PerformanceReviewRequestMapper()
        {
            CreateMap<PerformanceReviewRequest, PerformanceReview>()
                .ForMember(dest => dest.Review, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.review)));
        }
    }
}
