using AutoMapper;
using Naava.Application.DTO.InsurancePlan;
using Naava.Application.DTO.VOB;
using Naava.Core.Entities;
using Newtonsoft.Json;

namespace Naava.Application.Mappers
{
    public class VOBMapperProfile : Profile
    {
        public VOBMapperProfile()
        {
            CreateMap<VOB, VOBResponse>()
                    .ForMember(dest => dest.IncludedDiagnosisCode, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<DiagnosisCodeClass>>(src.IncludedDiagnosisCode)))
                .ForMember(dest => dest.IncludedCPTCode, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<CPTCodeClass>>(src.IncludedCPTCode)))
                .ForMember(dest => dest.ExcludedDiagnosisCode, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<DiagnosisCodeClass>>(src.ExcludedDiagnosisCode)))
                .ForMember(dest => dest.ExcludedCPTCode, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<List<CPTCodeClass>>(src.ExcludedCPTCode)))
                .ForMember(dest => dest.BariatricLifeMax, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<BariatricLifeMaxClass>(src.BariatricLifeMax)))
                .ForMember(dest => dest.BariatricSurgeryCopay, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<BariatricSurgeryCopayClass>(src.BariatricSurgeryCopay)))
                .ForMember(dest => dest.InpatientIndividual, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<PatientLeftOverClass>(src.InpatientIndividual)))
                .ForMember(dest => dest.InpatientFamily, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<PatientLeftOverClass>(src.InpatientFamily)))
                .ForMember(dest => dest.OutpatientIndividual, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<PatientLeftOverClass>(src.OutpatientIndividual)))
                .ForMember(dest => dest.OutpatientFamily, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<PatientLeftOverClass>(src.OutpatientFamily)))

                .ForMember(dest => dest.Hospital, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<HospitalClass>(src.Hospital)))
                .ForMember(dest => dest.BMI, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<BMIClass>(src.BMI)))
                .ForMember(dest => dest.WeightHistory, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<WeightHistoryClass>(src.WeightHistory)))
                .ForMember(dest => dest.MedicalWeightLossProgram, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<MedicalWeightLossProgramClass>(src.MedicalWeightLossProgram)))
                .ForMember(dest => dest.ClinicalPOllicyBulletin, opt => opt.MapFrom(src => JsonConvert.DeserializeObject<ClinicalPOllicyBulletinfile>(src.ClinicalPOllicyBulletin)));

            CreateMap<VOBRequest, VOB>()
                   .ForMember(dest => dest.IncludedDiagnosisCode, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.IncludedDiagnosisCode)))
                   .ForMember(dest => dest.IncludedCPTCode, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.IncludedCPTCode)))
                   .ForMember(dest => dest.ExcludedDiagnosisCode, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.ExcludedDiagnosisCode)))
                   .ForMember(dest => dest.ExcludedCPTCode, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.ExcludedCPTCode)))
                   .ForMember(dest => dest.BariatricLifeMax, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.BariatricLifeMax)))
                   .ForMember(dest => dest.BariatricSurgeryCopay, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.BariatricSurgeryCopay)))
                   .ForMember(dest => dest.InpatientIndividual, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.InpatientIndividual)))
                   .ForMember(dest => dest.InpatientFamily, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.InpatientFamily)))
                   .ForMember(dest => dest.OutpatientIndividual, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.OutpatientIndividual)))
                   .ForMember(dest => dest.OutpatientFamily, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.OutpatientFamily)))
                   .ForMember(dest => dest.Hospital, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.Hospital)))
                   .ForMember(dest => dest.BMI, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.BMI)))
                   .ForMember(dest => dest.WeightHistory, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.WeightHistory)))
                   .ForMember(dest => dest.MedicalWeightLossProgram, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.MedicalWeightLossProgram)))
                   .ForMember(dest => dest.ClinicalPOllicyBulletin, opt => opt.MapFrom(src => JsonConvert.SerializeObject(src.ClinicalPOllicyBulletin)));

        }
    }

}
