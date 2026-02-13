using AutoMapper;
using Naava.Application.DTO.NaavaTask;
using Naava.Core.Entities;
using Newtonsoft.Json;

namespace Naava.Application.Mappers
{
    public class TaskForRoleMapper : Profile
    {
        public TaskForRoleMapper()
        {
            CreateMap<NaavaTaskRequest, NaavaTask>()
                 //.ForMember(dest => dest.Video, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.video)))
                 .ForMember(dest => dest.Resources, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.resources)));

            CreateMap<NaavaTask, NaavaTaskResponse>()
                   // .ForMember(dest => dest.video, opt => opt.MapFrom(src => JsonConvert.DeserializeObject(src.Video)))
                   .ForMember(dest => dest.resources, opt => opt.MapFrom(src => JsonConvert.DeserializeObject(src.Resources)));
        }
    }


}
