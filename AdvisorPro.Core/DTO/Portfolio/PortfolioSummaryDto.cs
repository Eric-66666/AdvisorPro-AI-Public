using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvisorPro.Core.DTO.Portfolio
{
    //For all
    public class PortfolioSummaryDto
    {
        public Guid ClientId { get; set; }

        public decimal TotalValue { get; set; }
        public decimal TotalProfitLoss { get; set; }

        public List<AssetBreakdownDto> AssetBreakdown { get; set; } = new();
    }
}
