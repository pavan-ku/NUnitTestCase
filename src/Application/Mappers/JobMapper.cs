using AutoMapper;
using Naava.Application.DTO.Job;
using Naava.Core.Entities;
using Newtonsoft.Json;

namespace Naava.Application.Mappers
{
    public class JobMapper : Profile
    {
        public JobMapper()
        {
            CreateMap<JobRequest, Job>().ReverseMap();
            CreateMap<Job, JobResponse>().ReverseMap();
        }


    }
    public class JobResponseProfile : Profile
    {
        public JobResponseProfile()
        {
            CreateMap<Job, JobResponse>().
                ForMember(dest => dest.SocialMedias, opt => opt.MapFrom(src => JsonConvert.DeserializeObject(src.SocialMedias)));
        }
    }
    public class JobRequestProfile : Profile
    {
        public JobRequestProfile()
        {
            CreateMap<JobRequest, Job>().
                ForMember(dest => dest.SocialMedias, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.SocialMedias)));
        }
    }
}
