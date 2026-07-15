namespace AdvisorPro.Core.DTO.Ai
{
    public class AiClientSummaryResponseDto
    {
        public string Summary { get; set; } = string.Empty;
        public List<string> KeyInsights { get; set; } = new();
        public List<string> RiskWarnings { get; set; } = new();
        public List<string> SuggestedNextSteps { get; set; } = new();
        public DateTime GeneratedAt { get; set; }
    }
}
