namespace Naava.Application.DTO.MarketingMetricsReport
{
    public record MarketingMetricsReportResponse
    {
        public string ShortName { get; set; }
        public string CampaignName { get; set; }
        public int ProspectAddressed { get; set; }
        public int Converted { get; set; }
        public int ConversionRatio { get; set; }
    }
}
