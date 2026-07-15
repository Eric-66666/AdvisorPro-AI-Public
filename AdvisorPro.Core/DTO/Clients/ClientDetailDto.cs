using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvisorPro.Core.DTO.Clients
{
    //Read - single
    public class ClientDetailDto
    {
        public Guid Id { get; set; }
        public Guid AdvisorId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone {  get; set; }
        public string RiskLevel { get; set; } = string.Empty;
        public string? InvestmentPreferences { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
