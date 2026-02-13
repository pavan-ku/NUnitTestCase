using AutoMapper;
using Naava.Application.DTO.MarketingTemplate;
using Naava.Core.Entities;
using System.Text.Json;

namespace Naava.Application.Mappers
{
    public class MarketingTemplateMapperProfile : Profile
    {
        public MarketingTemplateMapperProfile()
        {
            CreateMap<MarketingTemplateRequest, MarketingTemplate>()
                .ForMember(dest => dest.templatedetails, opt =>
                    opt.MapFrom((src, _) => JsonSerializer.Serialize(src.templatedetails)));
            CreateMap<MarketingTemplate, MarketingTemplateResponse>()
                .ForMember(dest => dest.templatedetails, opt =>
                    opt.MapFrom((src, _) => JsonSerializer.Deserialize<MarketingTemplateInfo>(src.templatedetails)));
        }
    }


}
