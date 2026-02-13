using AutoMapper;
using Naava.Application.DTO.MedicalDetails;
using Naava.Core.Entities;
using System.Text.Json;

namespace Naava.Application.Mappers
{
    public class MedicalDetailsMapperProfile : Profile
    {
        public MedicalDetailsMapperProfile()
        {
            CreateMap<MedicalDetailsRequest, MedicalDetails>()
                .ForMember(dest => dest.Allergies, opt => opt.MapFrom((src, _) => JsonSerializer.Serialize(src.allergies)));
            CreateMap<MedicalDetails, MedicalDetailsResponse>()
                .ForMember(dest => dest.allergies, opt => opt.MapFrom((src, _) =>
                JsonSerializer.Deserialize<List<Allergies>>(src.Allergies)))
;
        }

    }
}
