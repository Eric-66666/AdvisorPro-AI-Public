using AdvisorPro.Core.DTO.Portfolio;

namespace AdvisorPro.Core.DTO.Ai
{
    public class AiClientSummaryRequestDto
    {
        public AiClientProfileDto ClientProfile { get; set; } = new();
        public AiPortfolioSummaryDto PortfolioSummary { get; set; } = new();
        public List<AssetBreakdownDto> AssetBreakdown { get; set; } = new();
        public List<AiInvestmentDto> Investments { get; set; } = new();
    }
}
