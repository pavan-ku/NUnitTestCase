using AutoMapper;
using Naava.Application.DTO.EmailSmsTemplate;
using Naava.Core.Entities;
using System.Text.Json;

namespace Naava.Application.Mappers
{
    public class EmailSmsTemplateMapperProfile : Profile
    {
        public EmailSmsTemplateMapperProfile()
        {
            CreateMap<EmailSmsTemplateRequest, EmailSmsTemplate>()
               .ForMember(dest => dest.TemplateDetails, opt =>
                    opt.MapFrom((src, _) => JsonSerializer.Serialize(src.TemplateDetails)));
            CreateMap<EmailSmsTemplate, EmailSmstemplateResponse>()
                .ForMember(dest => dest.templateDetails, opt =>
                    opt.MapFrom((src, _) => JsonSerializer.Deserialize<EmailTemplateInfo>(src.TemplateDetails)));

        }
    }

}
