using AdvisorPro.Core.Domain.Entities;
using AdvisorPro.Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvisorPro.Core.DTO.Investments
{
    //Read - All
    public class InvestmentListItemDto
    {
        public Guid Id { get; set; }
        public Guid ClientId { get; set; }


        public string AssetType { get; set; } = string.Empty;
        public string Symbol { get; set; } = string.Empty;
        public decimal Units { get; set; }
        public decimal AveragePrice { get; set; }
        public decimal CurrentPrice { get; set; }


        public decimal PositionValue { get; set; }
        public decimal ProfitLoss {  get; set; }


        public DateTime CreatedAt {  get; set; }
    }
}
