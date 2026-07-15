using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvisorPro.Core.DTO.Portfolio
{
    //For each type
    public class AssetBreakdownDto
    {
        public string AssetType { get; set; } = string.Empty;

        public decimal TotalValue { get; set; }
    }
}
