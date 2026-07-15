using System;

namespace AdvisorPro.Core.DTO.Ai
{
    public class AiPortfolioSummaryDto
    {
        public Guid ClientId { get; set; }
        public decimal TotalValue { get; set; }
        public decimal TotalProfitLoss { get; set; }
    }
}
