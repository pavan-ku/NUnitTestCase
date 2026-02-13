using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;

namespace Naava.Application.DTO.InsurancePlan
{
    public record InsurancePlanRequest : AuditableRequest
    {
        public string EmployerName { get; set; }
        public string PlanName { get; set; }
        public string GroupCode { get; set; }
        public string Alphaprefix { get; set; }
        public DateTime ValidTill { get; set; }
        public DateTime LastChecked { get; set; }
        public string ProgramFrequency { get; set; }
        public string Notes { get; set; }
        public List<DiagnosisCodeClass> IncludedDiagnosisCode { get; set; }
        public List<CPTCodeClass> IncludedCPTCode { get; set; }
        public List<DiagnosisCodeClass> ExcludedDiagnosisCode { get; set; }
        public List<CPTCodeClass> ExcludedCPTCode { get; set; }
        public bool IsBariatricExcluded { get; set; }
        public BariatricLifeMaxClass BariatricLifeMax { get; set; }
        public BariatricSurgeryCopayClass BariatricSurgeryCopay { get; set; }
        public bool IsSpecialistOfficeVisitDeductible { get; set; }
        public string RepresentativeName { get; set; }
        public string ReferenceNum { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string FundingMode { get; set; }
        public string OtherInsurance { get; set; }
        public int Year { get; set; }
        public HospitalClass Hospital { get; set; }
        public BMIClass BMI { get; set; }
        public bool IsPsychEvaluationRequired { get; set; }
        public bool IsCardiacCleareceRequired { get; set; }
        public bool IsSleepStudyRequired { get; set; }
        public bool IsPrimaryCareClearenceRequired { get; set; }
        public bool IsPrimaryCareRecommendationRequired { get; set; }
        public WeightHistoryClass WeightHistory { get; set; }
        public MedicalWeightLossProgramClass MedicalWeightLossProgram { get; set; }
        public ClinicalPOllicyBulletinClass ClinicalPOllicyBulletin { get; set; }

    }

    public record DiagnosisCodeClass
    {
        public int id { get; set; }
        public string Code { get; set; }
    }

    public record CPTCodeClass
    {
        public int id { get; set; }
        public string Code { get; set; }
    }

    public record BariatricLifeMaxClass
    {
        public bool Value { get; set; }
        public string Amount { get; set; }
    }
    public record BariatricSurgeryCopayClass
    {
        public bool Value { get; set; }
        public string Amount { get; set; }
        public decimal CopayPercentageAmount { get; set; }
    }

    public record HospitalClass
    {
        public bool IsHospitalRequired { get; set; }
        public string Name { get; set; }
        public string Designation { get; set; }
    }

    public record BMIClass
    {
        public bool IsBMIRequired { get; set; }
        public List<BMIList> List { get; set; }
    }

    public record BMIList
    {
        public int From { get; set; }
        public int To { get; set; }
        public bool CoMorbidity { get; set; }
        public List<string> CoMorbList { get; set; }

    }
    public record WeightHistoryClass
    {
        public bool Value { get; set; }
        public string Text { get; set; }
    }
    public record MedicalWeightLossProgramClass
    {
        public bool Value { get; set; }
        public string Duration { get; set; }
    }
    public record ClinicalPOllicyBulletinClass
    {
        public bool Value { get; set; }
        public FileRequestDto? Url { get; set; }
    }
}
