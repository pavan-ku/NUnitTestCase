namespace Naava.Application.DTO.SurveyAnswer
{
    public record SentimentAnalysisResponse
    {
        public string PositiveFeedBack { get; set; }
        public string NegativeFeedBack { get; set; }
    }
}
