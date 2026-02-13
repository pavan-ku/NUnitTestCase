using AutoMapper;
using Naava.Application.DTO.UserPipeline;
using Naava.Core.Entities;
using Newtonsoft.Json;

namespace Naava.Application.Mappers
{
    public class UserPipelineMapper : Profile
    {
        public UserPipelineMapper()
        {
            CreateMap<UserPipelineRequest, UserPipeline>().ReverseMap();
            CreateMap<UserPipeline, UserPipelineResponse>().ReverseMap();
        }
    }
    public class UserpipelineRequestProfile : Profile
    {
        public UserpipelineRequestProfile()
        {
            CreateMap<UserPipelineRequest, UserPipeline>().
                ForMember(dest => dest.StageStatuses, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.StageStatuses)));
        }
    }
    public class UserPipelineREsponseProfile : Profile
    {
        public UserPipelineREsponseProfile()
        {
            CreateMap<UserPipeline, UserPipelineResponse>()
            .ForMember(dest => dest.StageStatuses, opt => opt.MapFrom(src => GetStageStatusesList(src.StageStatuses)));
            //CreateMap<UserPipeline, UserPipelineResponse>().
            //    ForMember(dest => dest.StageStatuses, opt => opt.MapFrom(src => JsonConvert.DeserializeObject(src.StageStatuses)));
        }
        private List<StageStatus> GetStageStatusesList(string stageStatusesJson)
        {
            var stageStatuses = JsonConvert.DeserializeObject<List<StageStatus>>(stageStatusesJson);
            return stageStatuses;
        }
    }
}
