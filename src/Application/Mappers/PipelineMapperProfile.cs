using AutoMapper;
using Naava.Application.DTO.Pipeline;
using Naava.Core.Entities;
using Newtonsoft.Json;

namespace Naava.Application.Mappers
{
    public class PipelineMapperProfile : Profile
    {
        public PipelineMapperProfile()
        {
            CreateMap<PipelineRequest, Pipeline>().ReverseMap();
            CreateMap<Pipeline, PipelineResponse>().ReverseMap();
        }

    }
    public class PipelineResponseProfile : Profile
    {
        public PipelineResponseProfile()
        {
            CreateMap<Pipeline, PipelineResponse>().
                ForMember(dest => dest.AssociatedStages, opt => opt.MapFrom(src => JsonConvert.DeserializeObject(src.AssociatedStages)));
        }
    }
    public class PipelineRequestProfile : Profile
    {
        public PipelineRequestProfile()
        {
            CreateMap<PipelineRequest, Pipeline>().
               ForMember(dest => dest.AssociatedStages, opt => opt.MapFrom(dest => JsonConvert.SerializeObject(dest.AssociatedStages)));
        }
    }
}
