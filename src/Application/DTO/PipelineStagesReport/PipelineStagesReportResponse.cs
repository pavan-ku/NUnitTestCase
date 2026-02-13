namespace Naava.Application.DTO.PipelineStagesReport
{
    public record PipelineStagesReportResponse
    {
        public string StageGrading { get; set; }
        public int AcquireCustomer { get; set; }
        public int EducateCustomer { get; set; }
        public int RegisterCustomer { get; set; }
        public int CheckAffordiability { get; set; }
        public int PlanMedicalServices { get; set; }
        public int PreparePatient { get; set; }
        public int ProvideCare { get; set; }
        public int ProvideAfterCare { get; set; }
    }

    public enum GradingType
    {
        LessThanThreeDays,
        ThreeToFiveDays,
        FiveToTenDays,
        GraterThanTenDays
    }
}
