using AutoMapper;
using Naava.Application.DTO.ReadyAppointmentTemplate;
using Naava.Core.Entities;
using System.Text.Json;

namespace Naava.Application.Mappers
{
    public class ReadyAppointmentMapperProfile : Profile
    {
        public ReadyAppointmentMapperProfile()
        {
            CreateMap<ReadyAppointmentTemplateRequest, ReadyAppointmentTemplate>()
                .ForMember(dest => dest.TemplateDetails, opt =>
                    opt.MapFrom((src, _) => JsonSerializer.Serialize(src.TemplateDetails)));

            CreateMap<ReadyAppointmentTemplate, ReadyAppointmentTemplateResponse>()
                .ForMember(dest => dest.TemplateDetails, opt =>
                    opt.MapFrom((src, _) => JsonSerializer.Deserialize<ReadyAppointmentTemplateInfo>(src.TemplateDetails)));

        }
    }
}
