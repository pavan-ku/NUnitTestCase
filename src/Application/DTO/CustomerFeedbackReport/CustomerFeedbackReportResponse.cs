namespace Naava.Application.DTO.CustomerFeedbackReport
{
    public record CustomerFeedbackReportResponse
    {
        public string CustomerName { get; set; }
        public string Rating { get; set; }
        public int sent { get; set; }
        public int Received { get; set; }
    }
}
