namespace Naava.Application.DTO.UserPipeline
{
    public record LeadAgingReportResponse
    {
        public Guid UserId { get; set; }
        public string Activity { get; set; }
        public DateTime TimeStamp { get; set; }
        public TimeSpan AgingInstant { get; set; }
        public TimeSpan AgingTotal { get; set; }
        public string Goal { get; set; }
        public string Deviation { get; set; }
    }
}
