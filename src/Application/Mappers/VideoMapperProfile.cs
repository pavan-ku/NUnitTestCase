using AutoMapper;
using Naava.Application.DTO.Video;
using Naava.Core.Entities;
using System.Text.Json;

namespace Naava.Application.Mappers
{
    public class VideoMapperProfile : Profile
    {
        public VideoMapperProfile()
        {
            CreateMap<VideoRequest, Video>().ReverseMap();
            CreateMap<Video, VideoResponse>()
                .ForMember(dest => dest.VideoFiles, opt => opt.MapFrom((src, _) => JsonSerializer.Deserialize<List<FileName>>(src.VideoFiles)));
            CreateMap<Video, VideoFileResponse>();
        }
    }
}
