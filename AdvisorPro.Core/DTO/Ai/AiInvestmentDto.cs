namespace AdvisorPro.Core.DTO.Ai
{
    public class AiInvestmentDto
    {
        public string AssetType { get; set; } = string.Empty;
        public string Symbol { get; set; } = string.Empty;
        public decimal Units { get; set; }
        public decimal PositionValue { get; set; }
        public decimal ProfitLoss { get; set; }
    }
}
