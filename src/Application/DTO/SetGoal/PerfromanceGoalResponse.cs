namespace Naava.Application.DTO.SetGoal
{
    public record PerfromanceGoalResponse
    {
        public int PerformanceGoalId { get; set; }
        public string description { get; set; }
        public int Q1 { get; set; }
        public int Q2 { get; set; }
        public int Q3 { get; set; }
        public int Q4 { get; set; }
        public int H1 { get; set; }
        public int H2 { get; set; }
        public int Anual { get; set; }
    }
}
