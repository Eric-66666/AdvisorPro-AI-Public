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
    //Create
    public class CreateInvestmentDto
    {
        [Required]
        public Guid ClientId { get; set; }


        [Required]
        public string AssetType { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Symbol { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal Units { get; set; }

        [Range(0, double.MaxValue)]
        public decimal AveragePrice { get; set; }

        [Range(0, double.MaxValue)]
        public decimal CurrentPrice { get; set; }
    }
}
