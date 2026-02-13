using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.InsurancePlan;

namespace Naava.Application.DTO.VOB
{
    public record VOBRequest : AuditableRequest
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
        public PatientLeftOverClass InpatientIndividual { get; set; }
        public PatientLeftOverClass InpatientFamily { get; set; }
        public PatientLeftOverClass OutpatientIndividual { get; set; }
        public PatientLeftOverClass OutpatientFamily { get; set; }
        public HospitalClass Hospital { get; set; }
        public BMIClass BMI { get; set; }
        public bool IsPsychEvaluationRequired { get; set; }
        public bool IsCardiacCleareceRequired { get; set; }
        public bool IsSleepStudyRequired { get; set; }
        public bool IsPrimaryCareClearenceRequired { get; set; }
        public bool IsPrimaryCareRecommendationRequired { get; set; }
        public WeightHistoryClass WeightHistory { get; set; }
        public MedicalWeightLossProgramClass MedicalWeightLossProgram { get; set; }
        public ClinicalPOllicyBulletinClass? ClinicalPOllicyBulletin { get; set; }
        public Guid UserId { get; set; }
        public int InsuranceId { get; set; }
    }

    public class PatientLeftOverClass
    {
        public string Deductible { get; set; }
        public string UsedUp { get; set; }
        public string LeftOver { get; set; }
        public DateTime Date { get; set; }
        public string Coinsurance { get; set; }
        public string OutOfPocketMaxUsedUp { get; set; }
        public string OutOfPocketMaxLeftOver { get; set; }
        public string OutOfMax { get; set; }

    }
}
