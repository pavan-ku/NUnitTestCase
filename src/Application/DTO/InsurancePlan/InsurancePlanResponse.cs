using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.InsurancePlan
{
    public record InsurancePlanResponse : AuditableResponse
    {
        public string employerName { get; set; }
        public string planName { get; set; }
        public string groupCode { get; set; }
        public string alphaprefix { get; set; }
        public DateTime validTill { get; set; }
        public DateTime lastChecked { get; set; }
        public string programFrequency { get; set; }
        public string notes { get; set; }
        public List<DiagnosisCodeClass> includedDiagnosisCode { get; set; }
        public List<CPTCodeClass> includedCPTCode { get; set; }
        public List<DiagnosisCodeClass> excludedDiagnosisCode { get; set; }
        public List<CPTCodeClass> excludedCPTCode { get; set; }
        public bool isBariatricExcluded { get; set; }
        public BariatricLifeMaxClass bariatricLifeMax { get; set; }
        public BariatricSurgeryCopayClass bariatricSurgeryCopay { get; set; }
        public bool isSpecialistOfficeVisitDeductible { get; set; }
        public string representativeName { get; set; }
        public string referenceNum { get; set; }
        public DateTime effectiveDate { get; set; }
        public string fundingMode { get; set; }
        public string otherInsurance { get; set; }
        public int year { get; set; }
        public HospitalClass hospital { get; set; }
        public BMIClass bMI { get; set; }
        public bool isPsychEvaluationRequired { get; set; }
        public bool isCardiacCleareceRequired { get; set; }
        public bool isSleepStudyRequired { get; set; }
        public bool isPrimaryCareClearenceRequired { get; set; }
        public bool isPrimaryCareRecommendationRequired { get; set; }
        public WeightHistoryClass weightHistory { get; set; }
        public MedicalWeightLossProgramClass medicalWeightLossProgram { get; set; }
        public ClinicalPOllicyBulletinfile? clinicalPOllicyBulletin { get; set; }

    }
    public record ClinicalPOllicyBulletinfile
    {
        public bool value { get; set; }
        public string fileinfo { get; set; }
    }

}
