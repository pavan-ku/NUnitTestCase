using AutoMapper;
using Naava.Application.DTO.InsurancePlan;
using Naava.Core.Entities;
using Newtonsoft.Json;

namespace Naava.Application.Mappers
{
    public class InsurancePlanMapper
    {
        public class InsurancePlanResponseMappingProfile : Profile
        {
            public InsurancePlanResponseMappingProfile()
            {
                CreateMap<InsurancePlan, InsurancePlanResponse>()
                    .ForMember(dest => dest.includedDiagnosisCode, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<DiagnosisCodeClass>>(src.IncludedDiagnosisCode)))
                .ForMember(dest => dest.includedCPTCode, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<CPTCodeClass>>(src.IncludedCPTCode)))
                .ForMember(dest => dest.excludedDiagnosisCode, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<DiagnosisCodeClass>>(src.ExcludedDiagnosisCode)))
                .ForMember(dest => dest.excludedCPTCode, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<CPTCodeClass>>(src.ExcludedCPTCode)))
                .ForMember(dest => dest.bariatricLifeMax, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<BariatricLifeMaxClass>(src.BariatricLifeMax)))
                .ForMember(dest => dest.bariatricSurgeryCopay, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<BariatricSurgeryCopayClass>(src.BariatricSurgeryCopay)))
                .ForMember(dest => dest.hospital, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<HospitalClass>(src.Hospital)))
                .ForMember(dest => dest.bMI, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<BMIClass>(src.BMI)))
                .ForMember(dest => dest.weightHistory, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<WeightHistoryClass>(src.WeightHistory)))
                .ForMember(dest => dest.medicalWeightLossProgram, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<MedicalWeightLossProgramClass>(src.MedicalWeightLossProgram)))
                .ForMember(dest => dest.clinicalPOllicyBulletin, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<ClinicalPOllicyBulletinfile>(src.ClinicalPOllicyBulletin)));

            }
        }

        public class InsurancePlanRequestMappingProfile : Profile
        {
            public InsurancePlanRequestMappingProfile()
            {
                CreateMap<InsurancePlanRequest, InsurancePlan>()
                    .ForMember(dest => dest.IncludedDiagnosisCode, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.IncludedDiagnosisCode)))
                    .ForMember(dest => dest.IncludedCPTCode, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.IncludedCPTCode)))
                    .ForMember(dest => dest.ExcludedDiagnosisCode, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.ExcludedDiagnosisCode)))
                    .ForMember(dest => dest.ExcludedCPTCode, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.ExcludedCPTCode)))
                    .ForMember(dest => dest.BariatricLifeMax, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.BariatricLifeMax)))
                    .ForMember(dest => dest.BariatricSurgeryCopay, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.BariatricSurgeryCopay)))
                    .ForMember(dest => dest.Hospital, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.Hospital)))
                    .ForMember(dest => dest.BMI, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.BMI)))
                    .ForMember(dest => dest.WeightHistory, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.WeightHistory)))
                    .ForMember(dest => dest.MedicalWeightLossProgram, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.MedicalWeightLossProgram)))
                    .ForMember(dest => dest.ClinicalPOllicyBulletin, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.ClinicalPOllicyBulletin)));
            }
        }
    }
}
