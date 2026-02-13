using AutoMapper;
using Naava.Application.DTO.Diagnosis;
using Naava.Core.Entities;


namespace Naava.Application.Mappers
{
    public class DiagnosisCodeMapperProfile : Profile
    {
        public DiagnosisCodeMapperProfile()
        {
            CreateMap<DiagnosisCodeRequest, DiagnosisCodes>();
            CreateMap<DiagnosisCodes, DiagnosisCodeResponse>();

        }

    }
}
