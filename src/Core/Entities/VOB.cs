using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class VOB : AuditableEntity
    {
        public string EmployerName { get; set; }
        public string PlanName { get; set; }
        public string GroupCode { get; set; }
        public string Alphaprefix { get; set; }
        public DateTime ValidTill { get; set; }
        public DateTime LastChecked { get; set; }
        public string ProgramFrequency { get; set; }
        public string Notes { get; set; }
        public string IncludedDiagnosisCode { get; set; }
        public string IncludedCPTCode { get; set; }
        public string ExcludedDiagnosisCode { get; set; }
        public string ExcludedCPTCode { get; set; }
        public bool IsBariatricExcluded { get; set; }
        public string BariatricLifeMax { get; set; }
        public string BariatricSurgeryCopay { get; set; }
        public bool IsSpecialistOfficeVisitDeductible { get; set; }
        public string RepresentativeName { get; set; }
        public string ReferenceNum { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string FundingMode { get; set; }
        public string OtherInsurance { get; set; }
        public int Year { get; set; }
        public string InpatientIndividual { get; set; }
        public string InpatientFamily { get; set; }
        public string OutpatientIndividual { get; set; }
        public string OutpatientFamily { get; set; }
        public string Hospital { get; set; }
        public string BMI { get; set; }
        public bool IsPsychEvaluationRequired { get; set; }
        public bool IsCardiacCleareceRequired { get; set; }
        public bool IsSleepStudyRequired { get; set; }
        public bool IsPrimaryCareClearenceRequired { get; set; }
        public bool IsPrimaryCareRecommendationRequired { get; set; }
        public string WeightHistory { get; set; }
        public string MedicalWeightLossProgram { get; set; }
        public string ClinicalPOllicyBulletin { get; set; }

        public Guid UserId { get; set; }

        public int InsuranceId { get; set; }
        public virtual InsuranceBasicDetail InsuranceBasicDetail { get; set; }
    }
}
