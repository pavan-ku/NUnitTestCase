using AutoMapper;
using Naava.Application.DTO.SocialMediatemplate;
using Naava.Core.Entities;
using System.Text.Json;

namespace Naava.Application.Mappers
{
    public class SocialMediaTemplateMapperProfile : Profile
    {
        public SocialMediaTemplateMapperProfile()
        {
            CreateMap<SocialmediaTemplateRequest, SocialMediaTemplate>()
                .ForMember(dest => dest.TemplateDetails, opt =>
                    opt.MapFrom((src, _) => JsonSerializer.Serialize(src.TemplateDetails)));
            CreateMap<SocialMediaTemplate, SocialMediatemplateResponse>()
                .ForMember(dest => dest.templateDetails, opt => opt.MapFrom((src, _) => JsonSerializer.Deserialize<SocailMediaTemplateInfo>(src.TemplateDetails)));

        }

    }
}
