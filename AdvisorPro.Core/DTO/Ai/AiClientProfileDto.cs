using System;

namespace AdvisorPro.Core.DTO.Ai
{
    public class AiClientProfileDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string RiskLevel { get; set; } = string.Empty;
        public string? InvestmentPreferences { get; set; }
    }
}
